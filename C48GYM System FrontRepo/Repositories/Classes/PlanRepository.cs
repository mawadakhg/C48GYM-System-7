using C48GYM_System_FrontRepo.Contexts;
using C48GYM_System_FrontRepo.Entities;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace C48GYM_System_FrontRepo.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        public PlanRepository(GymDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct)
        {
            return await _context.Plans
                .AsNoTracking()
                .OrderByDescending(p => p.IsActive)
                .ThenBy(p => p.DurationDays)
                .ToListAsync(ct);
        }

        public async Task<IEnumerable<Plan>> GetActivePlansAsync(CancellationToken ct)
        {
            return await _context.Plans
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.DurationDays)
                .ToListAsync(ct);
        }
    }
}
