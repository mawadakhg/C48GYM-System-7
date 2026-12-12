using C48GYM_System_FrontRepo.Contexts;
using C48GYM_System_FrontRepo.Entities;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace C48GYM_System_FrontRepo.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        public MemberRepository(GymDbContext context) : base(context)
        {
        }

        public async Task<Member?> GetMemberWithMembershipsAsync(int id, CancellationToken ct)
        {
            return await _context.Members
                .AsNoTracking()
                .Include(m => m.Memberships)
                    .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<IEnumerable<Member>> GetMembersWithoutActiveMembershipAsync(CancellationToken ct)
        {
            return await _context.Members
                .AsNoTracking()
                .Where(m => !m.Memberships.Any(ms => ms.EndDate > DateTime.Now))
                .OrderBy(m => m.Name)
                .ToListAsync(ct);
        }
    }
}
