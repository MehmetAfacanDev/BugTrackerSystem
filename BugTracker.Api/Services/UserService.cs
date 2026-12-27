using BugTracker.Api.Dtos;
using BugTracker.Api.Entities;
using BugTracker.Api.Exceptions;
using BugTracker.Api.Repositories;

namespace BugTracker.Api.Services;

public interface IUserService
{
    Task RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<IReadOnlyList<UserDto>> GetAllAsync();
    Task ChangeRoleAsync(int userId, string roleName, CurrentUser admin);
}

public class UserService : IUserService
{
    private readonly IGenericRepository<User> _users;
    private readonly IGenericRepository<Role> _roles;
    private readonly ITokenService _tokens;
    private readonly ILogger<UserService> _logger;

    public UserService(IGenericRepository<User> users, IGenericRepository<Role> roles,
        ITokenService tokens, ILogger<UserService> logger)
    {
        _users = users;
        _roles = roles;
        _tokens = tokens;
        _logger = logger;
    }

    // Kayıt olan herkes TESTER başlar; yetkiyi yalnızca admin yükseltir
    public async Task RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _users.AnyAsync(u => u.Email == email))
            throw new BusinessRuleException("Bu e-posta adresiyle kayıtlı bir kullanıcı var.");

        var tester = (await _roles.ListAsync(r => r.Name == Roles.Tester)).Single();
        await _users.AddAsync(new User
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 11),
            RoleId = tester.Id
        });
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = (await _users.ListAsync(u => u.Email == email, u => u.Role)).FirstOrDefault();

        // Kullanıcı yoksa da parola yanlışsa da aynı mesaj
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            _logger.LogWarning("Başarısız giriş denemesi: {Email}", email);
            throw new UnauthorizedException("Geçersiz e-posta veya parola.");
        }

        var (token, expiresAt) = _tokens.CreateToken(user, user.Role!.Name);
        return new AuthResponseDto(token, user.Id, user.Email, user.FullName, user.Role.Name, expiresAt);
    }

    public async Task<IReadOnlyList<UserDto>> GetAllAsync() =>
        (await _users.ListAsync(null, u => u.Role))
            .Select(u => new UserDto(u.Id, u.FullName, u.Email, u.Role!.Name)).ToList();

    public async Task ChangeRoleAsync(int userId, string roleName, CurrentUser admin)
    {
        if (userId == admin.Id)
            throw new BusinessRuleException("Kendi rolünüzü değiştiremezsiniz.");

        var user = await _users.GetByIdAsync(userId) ?? throw new NotFoundException("Kullanıcı bulunamadı.");
        var role = (await _roles.ListAsync(r => r.Name == roleName)).Single();

        user.RoleId = role.Id;
        await _users.UpdateAsync(user);
        _logger.LogInformation("{UserId} numaralı kullanıcının rolü {Role} yapıldı (Admin: {AdminId})", userId, roleName, admin.Id);
    }
}
