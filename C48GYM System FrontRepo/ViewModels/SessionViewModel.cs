namespace C48GYM_System_FrontRepo.ViewModels
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public string TrainerName { get; set; } = null!;
        public string Day { get; set; } = null!;
        public string Month { get; set; } = null!;
        public string Date { get; set; } = null!;
        public string Time { get; set; } = null!;
        public int Capacity { get; set; }
        public string Status { get; set; } = null!;
    }
}
