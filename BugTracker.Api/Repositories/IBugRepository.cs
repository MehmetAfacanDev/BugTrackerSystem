using BugTracker.Api.Dtos;
using BugTracker.Api.Entities;

namespace BugTracker.Api.Repositories;

// Hataya özel sorgular; ortak CRUD genel depodan gelir
public interface IBugRepository : IGenericRepository<Bug>
{
    Task<PagedResult<Bug>> GetPagedAsync(int pageNumber, int pageSize, string? status, int? projectId, int? reporterId);
    Task<Bug?> GetWithDetailsAsync(int id); // İlişkili kayıtlar ve yorumlarla (Include)
}
