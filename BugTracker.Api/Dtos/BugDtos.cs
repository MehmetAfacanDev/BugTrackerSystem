namespace BugTracker.Api.Dtos;

public class CreateBugDto
{
    public int ProjectId { get; set; }
    public int FoundInReleaseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string StepsToReproduce { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty;
    public string Severity { get; set; } = "Medium";
}

public class ChangeStatusDto
{
    public string Status { get; set; } = string.Empty;
    public string? Note { get; set; }          // Red ve yeniden açmada zorunlu
    public int? FixedInReleaseId { get; set; } // Teste gönderirken zorunlu
}

public class AssignBugDto
{
    public int DeveloperId { get; set; }
}

public class AddCommentDto
{
    public string Text { get; set; } = string.Empty;
}

public class BugDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string StepsToReproduce { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string FoundInVersion { get; set; } = string.Empty;
    public string? FixedInVersion { get; set; }
    public int ReporterId { get; set; }
    public string ReporterName { get; set; } = string.Empty;
    public int? AssigneeId { get; set; }
    public string? AssigneeName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// Detay: hata + 1-N alt kayıtlar + bu kullanıcının yapabileceği durum geçişleri
public class BugDetailDto : BugDto
{
    public IReadOnlyList<CommentDto> Comments { get; set; } = [];
    public IReadOnlyList<string> AllowedStatuses { get; set; } = [];
}

public record CommentDto(int Id, int BugId, int AuthorId, string AuthorName, string Type, string Text, DateTime CreatedAt);
