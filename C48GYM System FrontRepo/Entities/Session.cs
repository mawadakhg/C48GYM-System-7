namespace C48GYM_System_FrontRepo.Entities
{
    public class Session
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public int TrainerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }

        public Trainer Trainer { get; set; } = null!;

        public string Status
        {
            get
            {
                var now = DateTime.Now;
                if (StartDate > now) return "Upcoming";
                return EndDate > now ? "Ongoing" : "Completed";
            }
        }
    }
}
