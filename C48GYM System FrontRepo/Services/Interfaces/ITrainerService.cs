using C48GYM_System_FrontRepo.ViewModels;

namespace C48GYM_System_FrontRepo.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct);
        Task<(bool Success, string Message)> CreateTrainerAsync(CreateTrainerViewModel newTrainer, CancellationToken ct);
        Task<(UpdateTrainerViewModel? Trainer, string? Error)> GetTrainerToUpdateAsync(int id, CancellationToken ct);
        Task<(bool Success, string Message)> UpdateTrainerAsync(int id, UpdateTrainerViewModel updatedTrainer, CancellationToken ct);
        Task<(bool Success, string Message)> DeleteTrainerAsync(int id, CancellationToken ct);
    }
}
