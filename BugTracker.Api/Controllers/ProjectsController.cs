using BugTracker.Api.Dtos;
using BugTracker.Api.Entities;
using BugTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BugTracker.Api.Controllers;

[ApiController]
[Route("api/projects")]
[Authorize]
public class ProjectsController(IProjectService projects) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await projects.GetAllAsync());

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(CreateProjectDto dto) => StatusCode(201, await projects.CreateAsync(dto));

    // Sürümü geliştirici de açabilir
    [HttpPost("{id:int}/releases")]
    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> AddRelease(int id, CreateReleaseDto dto) =>
        StatusCode(201, await projects.AddReleaseAsync(id, dto));
}
