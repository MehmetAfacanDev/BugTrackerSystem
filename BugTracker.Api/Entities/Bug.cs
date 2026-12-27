namespace BugTracker.Api.Entities;

// Sistemin ana kaydı: hata (1) -> yorum ve hareket geçmişi (N)
public class Bug : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string StepsToReproduce { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty; // "Chrome 140 / Windows 11"
    public string Severity { get; set; } = "Medium";
    public string Status { get; set; } = BugStatus.New;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    // Sürüm takibi: hata hangi sürümde bulundu, hangisinde çözüldü
    public int FoundInReleaseId { get; set; }
    public Release? FoundInRelease { get; set; }
    public int? FixedInReleaseId { get; set; }
    public Release? FixedInRelease { get; set; }

    public int ReporterId { get; set; }   // Hatayı bulan test uzmanı
    public User? Reporter { get; set; }
    public int? AssigneeId { get; set; }  // Üzerinde çalışan geliştirici
    public User? Assignee { get; set; }

    public ICollection<BugComment> Comments { get; set; } = new List<BugComment>();
}
