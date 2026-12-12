using C48GYM_System_FrontRepo.Contexts;
using C48GYM_System_FrontRepo.Entities;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace C48GYM_System_FrontRepo.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(GymDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct)
        {
            return await _context.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .OrderByDescending(s => s.StartDate)
                .ToListAsync(ct);
        }

        public async Task<Session?> GetWithTrainerAsync(int id, CancellationToken ct)
        {
            return await _context.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .FirstOrDefaultAsync(s => s.Id == id, ct);
        }

        public async Task<IEnumerable<Session>> GetUpcomingAsync(int take, CancellationToken ct)
        {
            var now = DateTime.Now;

            return await _context.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .Where(s => s.StartDate > now)
                .OrderBy(s => s.StartDate)
                .Take(take)
                .ToListAsync(ct);
        }
    }
}
