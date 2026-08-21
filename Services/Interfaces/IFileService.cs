using Microsoft.AspNetCore.Http;

namespace RecruitmentPlatform.Services.Interfaces
{
    public interface IFileService
    {
        Task<string?> UploadFileAsync(IFormFile file, string targetFolder, string[] allowedExtensions, long maxFileSizeBytes = 10 * 1024 * 1024);
        void DeleteFile(string relativeFilePath);
    }
}
