using System.Security.Claims;
using BugTracker.Api.Entities;

namespace BugTracker.Api.Services;

// İsteği yapan kullanıcı: bilgiler istek gövdesinden değil, yalnızca token'dan okunur
public record CurrentUser(int Id, string Role)
{
    public bool IsTester => Role == Roles.Tester;
    public bool IsDeveloper => Role == Roles.Developer;
    public bool IsAdmin => Role == Roles.Admin;

    public static CurrentUser From(ClaimsPrincipal principal) => new(
        int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!),
        principal.FindFirstValue(ClaimTypes.Role)!);
}
