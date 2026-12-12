using C48GYM_System_FrontRepo.Entities.Enums;

namespace C48GYM_System_FrontRepo.Entities
{
    public class Trainer
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public Gender Gender { get; set; }
        public Specialization Specialization { get; set; }
        public DateTime HireDate { get; set; }
        public string? Photo { get; set; }

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
