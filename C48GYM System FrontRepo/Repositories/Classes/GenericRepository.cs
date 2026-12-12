using System.Linq.Expressions;
using C48GYM_System_FrontRepo.Contexts;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace C48GYM_System_FrontRepo.Repositories.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly GymDbContext _context;

        public GenericRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct)
        {
            return await _context.Set<T>()
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<T?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Set<T>()
                .FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id, ct);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate, CancellationToken ct)
        {
            var query = _context.Set<T>().AsQueryable();
            if (predicate is not null) query = query.Where(predicate);
            return await query.CountAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct)
        {
            return await _context.Set<T>().AnyAsync(predicate, ct);
        }

        public async Task<int> AddAsync(T entity, CancellationToken ct)
        {
            await _context.Set<T>().AddAsync(entity, ct);
            return await _context.SaveChangesAsync(ct);
        }

        public async Task<int> UpdateAsync(T entity, CancellationToken ct)
        {
            _context.Set<T>().Update(entity);
            return await _context.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(T entity, CancellationToken ct)
        {
            _context.Set<T>().Remove(entity);
            return await _context.SaveChangesAsync(ct);
        }
    }
}
