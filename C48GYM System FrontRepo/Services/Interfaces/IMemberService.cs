using C48GYM_System_FrontRepo.ViewModels;

namespace C48GYM_System_FrontRepo.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct);
        Task<(bool Success, string Message)> CreateMemberAsync(CreateMemberViewModel newMember, CancellationToken ct);
        Task<(UpdateMemberViewModel? Member, string? Error)> GetMemberToUpdateAsync(int id, CancellationToken ct);
        Task<(bool Success, string Message)> UpdateMemberAsync(int id, UpdateMemberViewModel updatedMember, CancellationToken ct);
        Task<(bool Success, string Message)> DeleteMemberAsync(int id, CancellationToken ct);
    }
}
