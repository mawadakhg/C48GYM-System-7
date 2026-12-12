using C48GYM_System_FrontRepo.Contexts;
using C48GYM_System_FrontRepo.Entities;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace C48GYM_System_FrontRepo.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(GymDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Trainer>> GetAllOrderedAsync(CancellationToken ct)
        {
            return await _context.Trainers
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .ToListAsync(ct);
        }
    }
}
