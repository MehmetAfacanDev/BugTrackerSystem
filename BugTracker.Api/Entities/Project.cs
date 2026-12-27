namespace BugTracker.Api.Entities;

// Test edilen yazılım projesi (1) -> sürümleri (N)
public class Project : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty; // Benzersiz kısa kod: "WEB"

    public ICollection<Release> Releases { get; set; } = new List<Release>();
}
