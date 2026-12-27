namespace BugTracker.Api.Dtos;

public class RegisterDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public record AuthResponseDto(string Token, int UserId, string Email, string FullName, string Role, DateTime ExpiresAt);

public record UserDto(int Id, string FullName, string Email, string Role);

public class UpdateRoleDto
{
    public string Role { get; set; } = string.Empty;
}
