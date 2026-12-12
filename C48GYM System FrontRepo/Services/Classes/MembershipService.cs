using AutoMapper;
using C48GYM_System_FrontRepo.Entities;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using C48GYM_System_FrontRepo.Services.Interfaces;
using C48GYM_System_FrontRepo.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace C48GYM_System_FrontRepo.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMapper _mapper;

        public MembershipService(
            IMembershipRepository membershipRepository,
            IMemberRepository memberRepository,
            IPlanRepository planRepository,
            IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct)
        {
            var memberships = await _membershipRepository.GetAllWithDetailsAsync(ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<CreateMembershipViewModel> GetCreateFormAsync(int? memberId, CancellationToken ct)
        {
            var model = new CreateMembershipViewModel { MemberId = memberId };
            await PopulateDropdownsAsync(model, ct);
            return model;
        }

        public async Task PopulateDropdownsAsync(CreateMembershipViewModel model, CancellationToken ct)
        {
            var members = await _memberRepository.GetMembersWithoutActiveMembershipAsync(ct);
            var plans = await _planRepository.GetActivePlansAsync(ct);

            model.Members = members
                .Select(m => new SelectListItem($"{m.Name} · {m.Phone}", m.Id.ToString()))
                .ToList();

            model.Plans = plans
                .Select(p => new SelectListItem($"{p.Name} · {p.DurationDays} days · {p.Price:N0} EGP", p.Id.ToString()))
                .ToList();
        }

        public async Task<(bool Success, string Message)> CreateMembershipAsync(CreateMembershipViewModel newMembership, CancellationToken ct)
        {
            var member = await _memberRepository.GetByIdAsync(newMembership.MemberId!.Value, ct);
            if (member is null) return (false, "Member not found");

            var plan = await _planRepository.GetByIdAsync(newMembership.PlanId!.Value, ct);
            if (plan is null) return (false, "Plan not found");
            if (!plan.IsActive) return (false, "Only active plans can be assigned");

            if (await _membershipRepository.AnyAsync(ms => ms.MemberId == member.Id && ms.EndDate > DateTime.Now, ct))
                return (false, "This member already has an active membership");

            var startDate = DateTime.Now;
            var membership = new Membership
            {
                MemberId = member.Id,
                PlanId = plan.Id,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            var result = await _membershipRepository.AddAsync(membership, ct);

            return result > 0
                ? (true, $"{plan.Name} assigned to {member.Name} successfully")
                : (false, "Failed to create the membership");
        }

        public async Task<(bool Success, string Message)> CancelMembershipAsync(int id, CancellationToken ct)
        {
            var membership = await _membershipRepository.GetByIdAsync(id, ct);
            if (membership is null) return (false, "Membership not found");

            if (membership.EndDate <= DateTime.Now)
                return (false, "Only active memberships can be cancelled");

            var result = await _membershipRepository.DeleteAsync(membership, ct);

            return result > 0
                ? (true, "Membership cancelled successfully")
                : (false, "Failed to cancel the membership");
        }
    }
}
