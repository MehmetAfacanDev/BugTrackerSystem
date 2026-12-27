using System.Linq.Expressions;
using BugTracker.Api.Entities;

namespace BugTracker.Api.Repositories;

// Bütün varlıklar için ortak CRUD sözleşmesi
public interface IGenericRepository<T> where T : BaseEntity
{
    Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>>? filter = null, params Expression<Func<T, object?>>[] includes);
    Task<T?> GetByIdAsync(int id);
    Task<bool> AnyAsync(Expression<Func<T, bool>> filter);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}
