using System.ComponentModel.DataAnnotations;
using C48GYM_System_FrontRepo.Attributes;
using C48GYM_System_FrontRepo.Entities.Enums;

namespace C48GYM_System_FrontRepo.ViewModels
{
    public class CreateMemberViewModel : IValidatableObject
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

        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of birth")]
        public DateTime? DateOfBirth { get; set; }

        [EnumDataType(typeof(Gender), ErrorMessage = "Please select a gender")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Building number is required")]
        [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000")]
        [Display(Name = "Building number")]
        public int? BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 30 characters")]
        [RegularExpression(@"^[A-Za-z0-9\s]+$", ErrorMessage = "Street can contain letters, numbers and spaces only")]
        public string Street { get; set; } = null!;

        [Required(ErrorMessage = "City is required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "City must be between 2 and 30 characters")]
        [RegularExpression(@"^[A-Za-z0-9\s]+$", ErrorMessage = "City can contain letters, numbers and spaces only")]
        public string City { get; set; } = null!;

        [Display(Name = "Photo")]
        [AllowedImageExtensions]
        [MaxFileSize]
        public IFormFile? PhotoFile { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DateOfBirth.HasValue && DateOfBirth.Value.Date >= DateTime.Today)
                yield return new ValidationResult("Date of birth must be in the past", new[] { nameof(DateOfBirth) });
        }
    }
}
