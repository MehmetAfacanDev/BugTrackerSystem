using BugTracker.Api.Dtos;
using BugTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BugTracker.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IUserService users) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        await users.RegisterAsync(dto);
        return StatusCode(201, new { message = "Kayıt tamamlandı." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto) => Ok(await users.LoginAsync(dto));
}
