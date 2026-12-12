using C48GYM_System_FrontRepo.ViewModels;

namespace C48GYM_System_FrontRepo.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct);
        Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct);
        Task<CreateSessionViewModel> GetCreateFormAsync(CancellationToken ct);
        Task PopulateTrainersAsync(CreateSessionViewModel model, CancellationToken ct);
        Task<(bool Success, string Message)> CreateSessionAsync(CreateSessionViewModel newSession, CancellationToken ct);
        Task<(UpdateSessionViewModel? Session, string? Error)> GetSessionToUpdateAsync(int id, CancellationToken ct);
        Task<(bool Success, string Message)> UpdateSessionAsync(int id, UpdateSessionViewModel updatedSession, CancellationToken ct);
        Task<(bool Success, string Message)> DeleteSessionAsync(int id, CancellationToken ct);
    }
}
