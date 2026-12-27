using System.Linq.Expressions;
using BugTracker.Api.Data;
using BugTracker.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace BugTracker.Api.Repositories;

public class EfGenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly BugTrackerDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public EfGenericRepository(BugTrackerDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>>? filter = null, params Expression<Func<T, object?>>[] includes)
    {
        IQueryable<T> query = _dbSet.AsNoTracking();
        foreach (var include in includes)
            query = query.Include(include);
        if (filter != null)
            query = query.Where(filter);
        return await query.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> filter) => _dbSet.AnyAsync(filter);

    public async Task<T> AddAsync(T entity)
    {
        _dbSet.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    // Takip edilen nesnede yalnızca değişen sütunlar güncellenir
    public async Task UpdateAsync(T entity)
    {
        if (_context.Entry(entity).State == EntityState.Detached)
            _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
