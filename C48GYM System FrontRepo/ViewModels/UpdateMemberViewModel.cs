using System.ComponentModel.DataAnnotations;
using C48GYM_System_FrontRepo.Attributes;

namespace C48GYM_System_FrontRepo.ViewModels
{
    public class UpdateMemberViewModel
    {
        public string? Name { get; set; }

        public string? PhotoUrl { get; set; }

        [Display(Name = "New photo")]
        [AllowedImageExtensions]
        [MaxFileSize]
        public IFormFile? PhotoFile { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 100 characters")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be a valid Egyptian phone number")]
        public string Phone { get; set; } = null!;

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
    }
}
