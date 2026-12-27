namespace BugTracker.Api.Entities;

// Projenin bir sürümü: "1.2.0"
public class Release : BaseEntity
{
    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    public string Version { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}
