namespace BugTracker.Api.Entities;

// Bütün tabloların ortak alanları (DRY)
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
