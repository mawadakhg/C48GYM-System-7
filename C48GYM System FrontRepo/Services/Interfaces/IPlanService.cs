using C48GYM_System_FrontRepo.ViewModels;

namespace C48GYM_System_FrontRepo.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct);
        Task<(UpdatePlanViewModel? Plan, string? Error)> GetPlanToUpdateAsync(int id, CancellationToken ct);
        Task<(bool Success, string Message)> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct);
        Task<(bool Success, string Message)> ToggleStatusAsync(int id, CancellationToken ct);
    }
}
