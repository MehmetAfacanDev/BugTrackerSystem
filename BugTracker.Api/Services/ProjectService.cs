using BugTracker.Api.Dtos;
using BugTracker.Api.Entities;
using BugTracker.Api.Exceptions;
using BugTracker.Api.Repositories;

namespace BugTracker.Api.Services;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> GetAllAsync();
    Task<ProjectDto> CreateAsync(CreateProjectDto dto);
    Task<ReleaseDto> AddReleaseAsync(int projectId, CreateReleaseDto dto);
}

public class ProjectService : IProjectService
{
    private readonly IGenericRepository<Project> _projects;
    private readonly IGenericRepository<Release> _releases;

    public ProjectService(IGenericRepository<Project> projects, IGenericRepository<Release> releases)
    {
        _projects = projects;
        _releases = releases;
    }

    public async Task<IReadOnlyList<ProjectDto>> GetAllAsync()
    {
        var projects = await _projects.ListAsync(null, p => p.Releases);
        return projects.Select(p => new ProjectDto(p.Id, p.Name, p.Code,
            p.Releases.OrderBy(r => Version.Parse(r.Version))
                .Select(r => new ReleaseDto(r.Id, r.Version, r.Notes)).ToList())).ToList();
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectDto dto)
    {
        var code = dto.Code.Trim().ToUpperInvariant();
        if (await _projects.AnyAsync(p => p.Code == code))
            throw new BusinessRuleException("Bu proje kodu zaten kullanılıyor.");

        var project = await _projects.AddAsync(new Project { Name = dto.Name.Trim(), Code = code });
        return new ProjectDto(project.Id, project.Name, project.Code, []);
    }

    public async Task<ReleaseDto> AddReleaseAsync(int projectId, CreateReleaseDto dto)
    {
        if (!await _projects.AnyAsync(p => p.Id == projectId))
            throw new NotFoundException("Proje bulunamadı.");
        if (await _releases.AnyAsync(r => r.ProjectId == projectId && r.Version == dto.Version))
            throw new BusinessRuleException("Bu sürüm numarası projede zaten var.");

        var release = await _releases.AddAsync(new Release
        {
            ProjectId = projectId,
            Version = dto.Version,
            Notes = dto.Notes?.Trim() ?? string.Empty
        });
        return new ReleaseDto(release.Id, release.Version, release.Notes);
    }
}
