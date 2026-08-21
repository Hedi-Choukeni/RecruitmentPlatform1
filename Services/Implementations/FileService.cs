using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using RecruitmentPlatform.Services.Interfaces;

namespace RecruitmentPlatform.Services.Implementations
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;

        public FileService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string?> UploadFileAsync(IFormFile file, string targetFolder, string[] allowedExtensions, long maxFileSizeBytes = 10 * 1024 * 1024)
        {
            if (file == null || file.Length == 0) return null;
            if (file.Length > maxFileSizeBytes) throw new InvalidOperationException("File size exceeds maximum limit.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException($"Invalid file format. Allowed formats: {string.Join(", ", allowedExtensions)}");
            }

            var uploadsFolderPath = Path.Combine(_environment.WebRootPath, "uploads", targetFolder);
            if (!Directory.Exists(uploadsFolderPath))
            {
                Directory.CreateDirectory(uploadsFolderPath);
            }

            var uniqueFileName = $"{Guid.NewGuid()}_{DateTime.UtcNow.Ticks}{extension}";
            var fullPath = Path.Combine(uploadsFolderPath, uniqueFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{targetFolder}/{uniqueFileName}";
        }

        public void DeleteFile(string relativeFilePath)
        {
            if (string.IsNullOrEmpty(relativeFilePath)) return;
            var fullPath = Path.Combine(_environment.WebRootPath, relativeFilePath.TrimStart('/').TrimStart('\\'));
            if (File.Exists(fullPath))
            {
                try
                {
                    File.Delete(fullPath);
                }
                catch
                {
                    // Ignore deletion failures if locked
                }
            }
        }
    }
}
