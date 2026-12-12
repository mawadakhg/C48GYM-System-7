using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace C48GYM_System_FrontRepo.ViewModels
{
    public class CreateSessionViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 characters")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Please select a trainer")]
        [Display(Name = "Trainer")]
        public int? TrainerId { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [Display(Name = "Start date")]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [Display(Name = "End date")]
        public DateTime? EndDate { get; set; }

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25")]
        public int? Capacity { get; set; }

        [BindNever]
        [ValidateNever]
        public IEnumerable<SelectListItem> Trainers { get; set; } = new List<SelectListItem>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDate.HasValue && StartDate.Value <= DateTime.Now)
                yield return new ValidationResult("Start date must be in the future", new[] { nameof(StartDate) });

            if (StartDate.HasValue && EndDate.HasValue && EndDate.Value <= StartDate.Value)
                yield return new ValidationResult("End date must be after the start date", new[] { nameof(EndDate) });
        }
    }
}
