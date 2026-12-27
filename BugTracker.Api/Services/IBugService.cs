using BugTracker.Api.Dtos;

namespace BugTracker.Api.Services;

public interface IBugService
{
    Task<PagedResult<BugDto>> GetPagedAsync(int pageNumber, int pageSize, string? status, int? projectId, CurrentUser user);
    Task<BugDetailDto> GetByIdAsync(int id, CurrentUser user);
    Task<BugDto> CreateAsync(CreateBugDto dto, CurrentUser user);
    Task<BugDetailDto> ChangeStatusAsync(int id, ChangeStatusDto dto, CurrentUser user);
    Task<BugDetailDto> AssignAsync(int id, int developerId, CurrentUser user);
    Task<CommentDto> AddCommentAsync(int id, string text, CurrentUser user);
}
