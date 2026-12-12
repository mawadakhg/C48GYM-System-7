using C48GYM_System_FrontRepo.Services.Interfaces;

namespace C48GYM_System_FrontRepo.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        public const long MaxFileSizeInBytes = 2 * 1024 * 1024;
        public static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const string DefaultAvatar = "/images/default-avatar.png";
        private const string UploadsRoot = "uploads";

        private readonly IWebHostEnvironment _environment;

        public AttachmentService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string?> UploadAsync(IFormFile file, string folder, CancellationToken ct)
        {
            if (file is null || file.Length == 0 || file.Length > MaxFileSizeInBytes)
                return null;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return null;

            var directory = GetFolderPath(folder);
            Directory.CreateDirectory(directory);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(directory, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream, ct);

            return fileName;
        }

        public string GetFileUrl(string? fileName, string folder)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return DefaultAvatar;

            var safeName = Path.GetFileName(fileName);
            var fullPath = Path.Combine(GetFolderPath(folder), safeName);

            return File.Exists(fullPath)
                ? $"/{UploadsRoot}/{folder}/{safeName}"
                : DefaultAvatar;
        }

        public bool Delete(string? fileName, string folder)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            var fullPath = Path.Combine(GetFolderPath(folder), Path.GetFileName(fileName));
            if (!File.Exists(fullPath))
                return false;

            File.Delete(fullPath);
            return true;
        }

        private string GetFolderPath(string folder)
        {
            var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            return Path.Combine(webRoot, UploadsRoot, Path.GetFileName(folder));
        }
    }
}
