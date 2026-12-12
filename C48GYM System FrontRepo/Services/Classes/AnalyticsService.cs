using AutoMapper;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using C48GYM_System_FrontRepo.Services.Interfaces;
using C48GYM_System_FrontRepo.ViewModels;

namespace C48GYM_System_FrontRepo.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private const int NextSessionsCount = 4;
        private const int ExpiringSoonDays = 7;

        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;

        public AnalyticsService(
            IMemberRepository memberRepository,
            IMembershipRepository membershipRepository,
            ITrainerRepository trainerRepository,
            ISessionRepository sessionRepository,
            IMapper mapper)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }

        public async Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken ct)
        {
            var now = DateTime.Now;
            var soon = now.AddDays(ExpiringSoonDays);

            var totalMembers = await _memberRepository.CountAsync(null, ct);
            var membersWithActive = await _memberRepository.CountAsync(m => m.Memberships.Any(ms => ms.EndDate > now), ct);
            var activeMemberships = await _membershipRepository.CountAsync(ms => ms.EndDate > now, ct);
            var expiringSoon = await _membershipRepository.CountAsync(ms => ms.EndDate > now && ms.EndDate <= soon, ct);
            var totalTrainers = await _trainerRepository.CountAsync(null, ct);
            var upcoming = await _sessionRepository.CountAsync(s => s.StartDate > now, ct);
            var ongoing = await _sessionRepository.CountAsync(s => s.StartDate <= now && s.EndDate > now, ct);
            var completed = await _sessionRepository.CountAsync(s => s.EndDate <= now, ct);
            var nextSessions = await _sessionRepository.GetUpcomingAsync(NextSessionsCount, ct);

            return new AnalyticsViewModel
            {
                TotalMembers = totalMembers,
                MembersWithActiveMembership = membersWithActive,
                MembersWithoutActiveMembership = totalMembers - membersWithActive,
                ActiveMemberships = activeMemberships,
                ExpiringSoonMemberships = expiringSoon,
                TotalTrainers = totalTrainers,
                UpcomingSessions = upcoming,
                OngoingSessions = ongoing,
                CompletedSessions = completed,
                NextSessions = _mapper.Map<IEnumerable<SessionViewModel>>(nextSessions)
            };
        }
    }
}
