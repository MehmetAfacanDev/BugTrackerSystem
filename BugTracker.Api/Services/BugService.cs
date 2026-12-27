using BugTracker.Api.Dtos;
using BugTracker.Api.Entities;
using BugTracker.Api.Exceptions;
using BugTracker.Api.Hubs;
using BugTracker.Api.Repositories;
using Microsoft.AspNetCore.SignalR;

namespace BugTracker.Api.Services;

// Hata iş kuralları; kayıttan sonra SignalR odalarına bildirim gönderir
public class BugService : IBugService
{
    private readonly IBugRepository _bugs;
    private readonly IGenericRepository<BugComment> _comments;
    private readonly IGenericRepository<Release> _releases;
    private readonly IGenericRepository<User> _users;
    private readonly IHubContext<BugHub> _hub;
    private readonly ILogger<BugService> _logger;

    public BugService(
        IBugRepository bugs,
        IGenericRepository<BugComment> comments,
        IGenericRepository<Release> releases,
        IGenericRepository<User> users,
        IHubContext<BugHub> hub,
        ILogger<BugService> logger)
    {
        _bugs = bugs;
        _comments = comments;
        _releases = releases;
        _users = users;
        _hub = hub;
        _logger = logger;
    }

    public async Task<PagedResult<BugDto>> GetPagedAsync(int pageNumber, int pageSize, string? status, int? projectId, CurrentUser user)
    {
        pageNumber = Math.Max(pageNumber, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        // Veri sahipliği: test uzmanı yalnızca kendi açtığı hataları listeler
        var page = await _bugs.GetPagedAsync(pageNumber, pageSize, status, projectId, user.IsTester ? user.Id : null);
        var items = page.Items.Select(b => Fill(new BugDto(), b)).ToList();

        return new PagedResult<BugDto>(items, page.TotalCount, page.PageNumber, page.PageSize);
    }

    public async Task<BugDetailDto> GetByIdAsync(int id, CurrentUser user) =>
        ToDetail(await GetAccessibleAsync(id, user), user);

    public async Task<BugDto> CreateAsync(CreateBugDto dto, CurrentUser user)
    {
        var release = await _releases.GetByIdAsync(dto.FoundInReleaseId);
        if (release == null || release.ProjectId != dto.ProjectId)
            throw new BusinessRuleException("Seçilen sürüm bu projeye ait değil.");

        // İş kuralı: aynı projede aynı başlıklı açık bir hata varsa ikinci kez kaydedilemez
        var title = dto.Title.Trim();
        var lowered = title.ToLowerInvariant();
        if (await _bugs.AnyAsync(b => b.ProjectId == dto.ProjectId && b.Title.ToLower() == lowered
                && b.Status != BugStatus.Closed && b.Status != BugStatus.Rejected))
            throw new BusinessRuleException("Bu projede aynı başlıkla açık bir hata zaten var.");

        var bug = await _bugs.AddAsync(new Bug
        {
            ProjectId = dto.ProjectId,
            FoundInReleaseId = dto.FoundInReleaseId,
            Title = title,
            Description = dto.Description.Trim(),
            StepsToReproduce = dto.StepsToReproduce.Trim(),
            Environment = dto.Environment.Trim(),
            Severity = dto.Severity,
            ReporterId = user.Id
        });
        _logger.LogInformation("Yeni hata kaydedildi: {BugId} (Bildiren: {UserId})", bug.Id, user.Id);

        var created = Fill(new BugDto(), (await _bugs.GetWithDetailsAsync(bug.Id))!);
        await NotifyListsAsync("BugCreated", created);
        return created;
    }

    public async Task<BugDetailDto> ChangeStatusAsync(int id, ChangeStatusDto dto, CurrentUser user)
    {
        var bug = await GetAccessibleAsync(id, user);

        if (!BugWorkflow.IsValid(bug.Status, dto.Status))
            throw new BusinessRuleException($"'{bug.Status}' durumundan '{dto.Status}' durumuna geçilemez.");
        if (!BugWorkflow.CanPerform(bug, dto.Status, user))
            throw new ForbiddenException("Bu durum değişikliğini yapma yetkiniz yok.");

        var note = dto.Note?.Trim();
        if (dto.Status is BugStatus.Rejected or BugStatus.Reopened && string.IsNullOrEmpty(note))
            throw new BusinessRuleException("Reddederken veya yeniden açarken açıklama yazmalısınız.");

        var fixedVersion = string.Empty;
        if (dto.Status == BugStatus.ReadyForTest)
            fixedVersion = await SetFixedReleaseAsync(bug, dto.FixedInReleaseId);
        if (dto.Status == BugStatus.Reopened)
        {
            bug.FixedInReleaseId = null; // Çözüm tutmadı
            bug.FixedInRelease = null;
        }

        // Hatayı üstlenen geliştirici otomatik atanır
        if (dto.Status == BugStatus.InProgress && bug.AssigneeId == null && user.IsDeveloper)
            bug.AssigneeId = user.Id;

        var text = $"Durum: {bug.Status} → {dto.Status}";
        if (fixedVersion.Length > 0) text += $" (çözüm sürümü {fixedVersion})";

        bug.Status = dto.Status;
        bug.UpdatedAt = DateTime.UtcNow;
        await _bugs.UpdateAsync(bug);
        _logger.LogInformation("{BugId} numaralı hata {Status} durumuna alındı (Yapan: {UserId})", id, dto.Status, user.Id);

        // Hareket geçmişi ve test geri bildirimi alt kayıt olarak saklanır
        await SaveCommentAsync(id, user, CommentType.StatusChange, text);
        if (!string.IsNullOrEmpty(note))
            await SaveCommentAsync(id, user, user.IsTester ? CommentType.TestFeedback : CommentType.Comment, note);

        return await PublishUpdateAsync(id, user);
    }

    public async Task<BugDetailDto> AssignAsync(int id, int developerId, CurrentUser user)
    {
        var bug = await GetAccessibleAsync(id, user);
        if (bug.Status == BugStatus.Closed)
            throw new BusinessRuleException("Kapanmış hata atanamaz.");

        // Geliştirici yalnızca boştaki hatayı kendine alabilir; admin herkese atar
        if (user.IsDeveloper && (developerId != user.Id || (bug.AssigneeId != null && bug.AssigneeId != user.Id)))
            throw new ForbiddenException("Yalnızca atanmamış bir hatayı kendinize alabilirsiniz.");

        var developer = (await _users.ListAsync(u => u.Id == developerId, u => u.Role)).FirstOrDefault();
        if (developer?.Role?.Name != Roles.Developer)
            throw new BusinessRuleException("Hata yalnızca bir geliştiriciye atanabilir.");

        bug.AssigneeId = developer.Id;
        bug.UpdatedAt = DateTime.UtcNow;
        await _bugs.UpdateAsync(bug);
        await SaveCommentAsync(id, user, CommentType.StatusChange, $"Atanan geliştirici: {developer.FullName}");

        return await PublishUpdateAsync(id, user);
    }

    public async Task<CommentDto> AddCommentAsync(int id, string text, CurrentUser user)
    {
        var bug = await GetAccessibleAsync(id, user);

        // İş kuralı: kapanmış hataya yeni kayıt eklenemez
        if (bug.Status == BugStatus.Closed)
            throw new BusinessRuleException("Kapanmış hataya yorum eklenemez. Sorun tekrarlıyorsa yeni hata açın.");

        var type = user.IsTester ? CommentType.TestFeedback : CommentType.Comment;
        return await SaveCommentAsync(id, user, type, text.Trim());
    }

    // Yoksa da başkasınınsa da 404: kaydın varlığı sızmaz (IDOR önlemi)
    private async Task<Bug> GetAccessibleAsync(int id, CurrentUser user)
    {
        var bug = await _bugs.GetWithDetailsAsync(id);
        if (bug == null || (user.IsTester && bug.ReporterId != user.Id))
            throw new NotFoundException($"{id} numaralı hata bulunamadı.");
        return bug;
    }

    private async Task<string> SetFixedReleaseAsync(Bug bug, int? releaseId)
    {
        var release = releaseId == null ? null : await _releases.GetByIdAsync(releaseId.Value);
        if (release == null || release.ProjectId != bug.ProjectId)
            throw new BusinessRuleException("Teste göndermek için bu projeye ait bir çözüm sürümü seçin.");

        // İş kuralı: çözüm sürümü, hatanın bulunduğu sürümden yeni olmalı
        if (Version.Parse(release.Version) <= Version.Parse(bug.FoundInRelease!.Version))
            throw new BusinessRuleException($"Çözüm sürümü {bug.FoundInRelease.Version} sürümünden yeni olmalı.");

        bug.FixedInReleaseId = release.Id;
        bug.FixedInRelease = release;
        return release.Version;
    }

    private async Task<CommentDto> SaveCommentAsync(int bugId, CurrentUser user, string type, string text)
    {
        var comment = await _comments.AddAsync(new BugComment { BugId = bugId, AuthorId = user.Id, Type = type, Text = text });
        var author = await _users.GetByIdAsync(user.Id);
        var dto = new CommentDto(comment.Id, bugId, user.Id, author!.FullName, type, text, comment.CreatedAt);

        // CANLI: yalnızca bu hatanın odasındakilere
        await _hub.Clients.Group(BugHub.BugGroup(bugId)).SendAsync("CommentAdded", dto);
        return dto;
    }

    private async Task<BugDetailDto> PublishUpdateAsync(int id, CurrentUser user)
    {
        var bug = (await _bugs.GetWithDetailsAsync(id))!;
        var summary = Fill(new BugDto(), bug);

        // CANLI: detay ekranı açık olanlar ve listeler
        await _hub.Clients.Group(BugHub.BugGroup(id)).SendAsync("BugUpdated", summary);
        await NotifyListsAsync("BugListChanged", summary);

        return ToDetail(bug, user);
    }

    // Listeyi görenler: geliştirici/admin odası ve hatayı bildiren test uzmanı
    private Task NotifyListsAsync(string eventName, BugDto bug) =>
        _hub.Clients.Groups(BugHub.StaffGroup, BugHub.UserGroup(bug.ReporterId)).SendAsync(eventName, bug);

    private static BugDetailDto ToDetail(Bug bug, CurrentUser user)
    {
        var dto = Fill(new BugDetailDto(), bug);
        dto.Comments = bug.Comments.OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)
            .Select(c => new CommentDto(c.Id, c.BugId, c.AuthorId, c.Author?.FullName ?? "-", c.Type, c.Text, c.CreatedAt))
            .ToList();
        dto.AllowedStatuses = BugWorkflow.AllowedFor(bug, user);
        return dto;
    }

    // Entity -> DTO dönüşümü tek yerde
    private static T Fill<T>(T dto, Bug b) where T : BugDto
    {
        dto.Id = b.Id;
        dto.Title = b.Title;
        dto.Description = b.Description;
        dto.StepsToReproduce = b.StepsToReproduce;
        dto.Environment = b.Environment;
        dto.Severity = b.Severity;
        dto.Status = b.Status;
        dto.ProjectId = b.ProjectId;
        dto.ProjectCode = b.Project?.Code ?? string.Empty;
        dto.FoundInVersion = b.FoundInRelease?.Version ?? string.Empty;
        dto.FixedInVersion = b.FixedInRelease?.Version;
        dto.ReporterId = b.ReporterId;
        dto.ReporterName = b.Reporter?.FullName ?? string.Empty;
        dto.AssigneeId = b.AssigneeId;
        dto.AssigneeName = b.Assignee?.FullName;
        dto.CreatedAt = b.CreatedAt;
        dto.UpdatedAt = b.UpdatedAt;
        return dto;
    }
}
