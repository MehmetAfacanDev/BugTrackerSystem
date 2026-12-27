namespace BugTracker.Api.Dtos;

public class CreateProjectDto
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public class CreateReleaseDto
{
    public string Version { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public record ReleaseDto(int Id, string Version, string Notes);

public record ProjectDto(int Id, string Name, string Code, IReadOnlyList<ReleaseDto> Releases);
