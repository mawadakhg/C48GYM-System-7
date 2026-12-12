using System.ComponentModel.DataAnnotations;
using C48GYM_System_FrontRepo.Services.Classes;

namespace C48GYM_System_FrontRepo.Attributes
{
    public class AllowedImageExtensionsAttribute : ValidationAttribute
    {
        public AllowedImageExtensionsAttribute()
        {
            ErrorMessage = $"Only {string.Join(", ", AttachmentService.AllowedExtensions)} images are allowed";
        }

        public override bool IsValid(object? value)
        {
            if (value is not IFormFile file) return true;

            return AttachmentService.AllowedExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant());
        }
    }
}
