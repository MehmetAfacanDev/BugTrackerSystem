using BugTracker.Api.Dtos;
using BugTracker.Api.Entities;
using BugTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BugTracker.Api.Controllers;

[ApiController]
[Route("api/bugs")]
[Authorize] // Token yoksa 401
public class BugsController(IBugService bugs) : ControllerBase
{
    private CurrentUser Me => CurrentUser.From(User);

    // GET /api/bugs?pageNumber=1&pageSize=10&status=New&projectId=1
    [HttpGet]
    public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10, string? status = null, int? projectId = null) =>
        Ok(await bugs.GetPagedAsync(pageNumber, pageSize, status, projectId, Me));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await bugs.GetByIdAsync(id, Me));

    [HttpPost]
    [Authorize(Roles = $"{Roles.Tester},{Roles.Admin}")] // Hatayı test uzmanı kaydeder
    public async Task<IActionResult> Create(CreateBugDto dto)
    {
        var created = await bugs.CreateAsync(dto, Me);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // Kimin hangi geçişi yapabileceği BugWorkflow'da denetlenir
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, ChangeStatusDto dto) =>
        Ok(await bugs.ChangeStatusAsync(id, dto, Me));

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> Assign(int id, AssignBugDto dto) =>
        Ok(await bugs.AssignAsync(id, dto.DeveloperId, Me));

    [HttpPost("{id:int}/comments")]
    public async Task<IActionResult> AddComment(int id, AddCommentDto dto) =>
        Ok(await bugs.AddCommentAsync(id, dto.Text, Me));
}
