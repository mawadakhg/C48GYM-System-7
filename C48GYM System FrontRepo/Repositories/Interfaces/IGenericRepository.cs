using System.Linq.Expressions;

namespace C48GYM_System_FrontRepo.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(CancellationToken ct);
        Task<T?> GetByIdAsync(int id, CancellationToken ct);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate, CancellationToken ct);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct);
        Task<int> AddAsync(T entity, CancellationToken ct);
        Task<int> UpdateAsync(T entity, CancellationToken ct);
        Task<int> DeleteAsync(T entity, CancellationToken ct);
    }
}
