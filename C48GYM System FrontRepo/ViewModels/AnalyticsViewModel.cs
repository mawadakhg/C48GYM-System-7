namespace C48GYM_System_FrontRepo.ViewModels
{
    public class AnalyticsViewModel
    {
        public int TotalMembers { get; set; }
        public int MembersWithActiveMembership { get; set; }
        public int MembersWithoutActiveMembership { get; set; }
        public int ActiveMemberships { get; set; }
        public int ExpiringSoonMemberships { get; set; }
        public int TotalTrainers { get; set; }
        public int UpcomingSessions { get; set; }
        public int OngoingSessions { get; set; }
        public int CompletedSessions { get; set; }
        public int TotalSessions => UpcomingSessions + OngoingSessions + CompletedSessions;
        public int CoveragePercent => TotalMembers == 0 ? 0 : (int)Math.Round(MembersWithActiveMembership * 100.0 / TotalMembers);
        public IEnumerable<SessionViewModel> NextSessions { get; set; } = new List<SessionViewModel>();
    }
}
