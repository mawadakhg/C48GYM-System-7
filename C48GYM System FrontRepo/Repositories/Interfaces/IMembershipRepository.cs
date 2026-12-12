using C48GYM_System_FrontRepo.Entities;

namespace C48GYM_System_FrontRepo.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetAllWithDetailsAsync(CancellationToken ct);
    }
}
