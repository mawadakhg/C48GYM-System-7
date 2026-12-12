using C48GYM_System_FrontRepo.Entities;

namespace C48GYM_System_FrontRepo.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithMembershipsAsync(int id, CancellationToken ct);
        Task<IEnumerable<Member>> GetMembersWithoutActiveMembershipAsync(CancellationToken ct);
    }
}
