using C48GYM_System_FrontRepo.Contexts;
using C48GYM_System_FrontRepo.Entities;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace C48GYM_System_FrontRepo.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        public MembershipRepository(GymDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Membership>> GetAllWithDetailsAsync(CancellationToken ct)
        {
            return await _context.Memberships
                .AsNoTracking()
                .Include(ms => ms.Member)
                .Include(ms => ms.Plan)
                .OrderByDescending(ms => ms.StartDate)
                .ToListAsync(ct);
        }
    }
}
