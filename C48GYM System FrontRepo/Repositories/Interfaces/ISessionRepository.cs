using C48GYM_System_FrontRepo.Entities;

namespace C48GYM_System_FrontRepo.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct);
        Task<Session?> GetWithTrainerAsync(int id, CancellationToken ct);
        Task<IEnumerable<Session>> GetUpcomingAsync(int take, CancellationToken ct);
    }
}
