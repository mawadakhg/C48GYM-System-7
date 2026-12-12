using AutoMapper;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using C48GYM_System_FrontRepo.Services.Interfaces;
using C48GYM_System_FrontRepo.ViewModels;

namespace C48GYM_System_FrontRepo.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository, IMapper mapper)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllPlansAsync(ct);
            return _mapper.Map<IEnumerable<PlanViewModel>>(plans);
        }

        public async Task<(UpdatePlanViewModel? Plan, string? Error)> GetPlanToUpdateAsync(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null) return (null, "Plan not found");
            if (!plan.IsActive) return (null, "This plan can not be edited");
            if (await HasCurrentMembershipsAsync(id, ct)) return (null, "This plan has active memberships and can not be edited");

            return (_mapper.Map<UpdatePlanViewModel>(plan), null);
        }

        public async Task<(bool Success, string Message)> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null) return (false, "Plan not found");
            if (!plan.IsActive) return (false, "This plan can not be edited");
            if (await HasCurrentMembershipsAsync(id, ct)) return (false, "This plan has active memberships and can not be edited");

            _mapper.Map(updatedPlan, plan);
            var result = await _planRepository.UpdateAsync(plan, ct);

            return result > 0
                ? (true, $"{plan.Name} updated successfully")
                : (false, "No changes were made to the plan");
        }

        public async Task<(bool Success, string Message)> ToggleStatusAsync(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null) return (false, "Plan not found");

            if (plan.IsActive && await HasCurrentMembershipsAsync(id, ct))
                return (false, "This plan has active memberships and can not be deactivated");

            plan.IsActive = !plan.IsActive;
            var result = await _planRepository.UpdateAsync(plan, ct);

            if (result <= 0) return (false, "Failed to change the plan status");

            return (true, plan.IsActive ? $"{plan.Name} activated successfully" : $"{plan.Name} deactivated successfully");
        }

        private Task<bool> HasCurrentMembershipsAsync(int planId, CancellationToken ct)
        {
            return _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
        }
    }
}
