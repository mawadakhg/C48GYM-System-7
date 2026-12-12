namespace C48GYM_System_FrontRepo.ViewModels
{
    public class SessionDetailsViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public int TrainerId { get; set; }
        public string TrainerName { get; set; } = null!;
        public string StartDate { get; set; } = null!;
        public string EndDate { get; set; } = null!;
        public string Duration { get; set; } = null!;
        public int Capacity { get; set; }
        public string Status { get; set; } = null!;
    }
}
