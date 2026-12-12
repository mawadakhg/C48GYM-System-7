using System.ComponentModel.DataAnnotations;
using C48GYM_System_FrontRepo.Services.Classes;

namespace C48GYM_System_FrontRepo.Attributes
{
    public class MaxFileSizeAttribute : ValidationAttribute
    {
        public MaxFileSizeAttribute()
        {
            ErrorMessage = $"The image must be {AttachmentService.MaxFileSizeInBytes / 1024 / 1024} MB or smaller";
        }

        public override bool IsValid(object? value)
        {
            if (value is not IFormFile file) return true;

            return file.Length <= AttachmentService.MaxFileSizeInBytes;
        }
    }
}
