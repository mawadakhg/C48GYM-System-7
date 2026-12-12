namespace C48GYM_System_FrontRepo.Services.Interfaces
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(IFormFile file, string folder, CancellationToken ct);
        string GetFileUrl(string? fileName, string folder);
        bool Delete(string? fileName, string folder);
    }
}
