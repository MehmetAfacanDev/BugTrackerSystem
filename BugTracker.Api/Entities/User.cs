namespace BugTracker.Api.Entities;

// Parolanın kendisi değil, yalnızca BCrypt özeti saklanır
public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public int RoleId { get; set; }
    public Role? Role { get; set; }
}
