using C48GYM_System_FrontRepo.ViewModels;

namespace C48GYM_System_FrontRepo.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct);
        Task<CreateMembershipViewModel> GetCreateFormAsync(int? memberId, CancellationToken ct);
        Task PopulateDropdownsAsync(CreateMembershipViewModel model, CancellationToken ct);
        Task<(bool Success, string Message)> CreateMembershipAsync(CreateMembershipViewModel newMembership, CancellationToken ct);
        Task<(bool Success, string Message)> CancelMembershipAsync(int id, CancellationToken ct);
    }
}
