using BugTracker.Api.Data;
using BugTracker.Api.Dtos;
using BugTracker.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace BugTracker.Api.Repositories;

public class EfBugRepository : EfGenericRepository<Bug>, IBugRepository
{
    public EfBugRepository(BugTrackerDbContext context) : base(context)
    {
    }

    private static IQueryable<Bug> WithRelations(IQueryable<Bug> query) => query
        .Include(b => b.Project)
        .Include(b => b.FoundInRelease)
        .Include(b => b.FixedInRelease)
        .Include(b => b.Reporter)
        .Include(b => b.Assignee);

    public async Task<PagedResult<Bug>> GetPagedAsync(int pageNumber, int pageSize, string? status, int? projectId, int? reporterId)
    {
        IQueryable<Bug> query = _dbSet.AsNoTracking();

        if (reporterId.HasValue) query = query.Where(b => b.ReporterId == reporterId);
        if (projectId.HasValue) query = query.Where(b => b.ProjectId == projectId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(b => b.Status == status);

        var totalCount = await query.CountAsync(); // Skip/Take'ten önce

        var items = await WithRelations(query)
            .OrderByDescending(b => b.CreatedAt).ThenByDescending(b => b.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Bug>(items, totalCount, pageNumber, pageSize);
    }

    public Task<Bug?> GetWithDetailsAsync(int id) => WithRelations(_dbSet)
        .Include(b => b.Comments.OrderBy(c => c.CreatedAt)).ThenInclude(c => c.Author)
        .FirstOrDefaultAsync(b => b.Id == id);
}
