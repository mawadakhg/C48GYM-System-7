using System.ComponentModel.DataAnnotations;

namespace C48GYM_System_FrontRepo.ViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan name")]
        public string? PlanName { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Duration is required")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        [Display(Name = "Duration (days)")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 500 characters")]
        public string Description { get; set; } = null!;
    }
}
