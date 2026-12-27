using BugTracker.Api.Dtos;
using BugTracker.Api.Entities;
using BugTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BugTracker.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = Roles.Admin)]
public class UsersController(IUserService users) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await users.GetAllAsync());

    [HttpPatch("{id:int}/role")]
    public async Task<IActionResult> ChangeRole(int id, UpdateRoleDto dto)
    {
        await users.ChangeRoleAsync(id, dto.Role, CurrentUser.From(User));
        return NoContent();
    }
}
