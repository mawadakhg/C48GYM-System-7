using C48GYM_System_FrontRepo.Entities;

namespace C48GYM_System_FrontRepo.Repositories.Interfaces
{
    public interface IPlanRepository : IGenericRepository<Plan>
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct);
        Task<IEnumerable<Plan>> GetActivePlansAsync(CancellationToken ct);
    }
}
