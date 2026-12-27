using BugTracker.Api.Entities;

namespace BugTracker.Api.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(User user, string roleName);
}
