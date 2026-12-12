using System.ComponentModel.DataAnnotations;
using C48GYM_System_FrontRepo.Attributes;
using C48GYM_System_FrontRepo.Entities.Enums;

namespace C48GYM_System_FrontRepo.ViewModels
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name can contain letters and spaces only")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 100 characters")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be a valid Egyptian phone number")]
        public string Phone { get; set; } = null!;

        [EnumDataType(typeof(Gender), ErrorMessage = "Please select a gender")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Please select a specialization")]
        [EnumDataType(typeof(Specialization), ErrorMessage = "Please select a specialization")]
        public Specialization? Specialization { get; set; }

        [Display(Name = "Photo")]
        [AllowedImageExtensions]
        [MaxFileSize]
        public IFormFile? PhotoFile { get; set; }
    }
}
