using EISAdvisors.Web.Models;

namespace EISAdvisors.Web.Services
{
    public class MediaValidationException : Exception
    {
        public MediaValidationException(string message) : base(message) { }
    }

    public interface IMediaStorageService
    {
        /// <summary>Validates and saves an uploaded file to wwwroot/media, returning a populated (not yet persisted) Media entity.</summary>
        Task<Media> SaveFileAsync(IFormFile file, string? description = null);

        /// <summary>Deletes the physical file backing a Media record, if it exists.</summary>
        void DeleteFile(Media media);
    }

    public class MediaStorageService : IMediaStorageService
    {
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private static readonly string[] AllowedVideoExtensions = { ".mp4", ".webm", ".avi", ".mov", ".mkv" };
        private const long MaxFileSizeBytes = 100 * 1024 * 1024;

        private readonly IWebHostEnvironment _env;

        public MediaStorageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<Media> SaveFileAsync(IFormFile file, string? description = null)
        {
            if (file == null || file.Length == 0)
                throw new MediaValidationException("Please select a file.");

            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            string mediaType;
            if (AllowedImageExtensions.Contains(fileExtension)) mediaType = "Image";
            else if (AllowedVideoExtensions.Contains(fileExtension)) mediaType = "Video";
            else throw new MediaValidationException("Invalid file type. Allowed: JPG, PNG, GIF, WebP (images) or MP4, WebM, AVI, MOV, MKV (videos).");

            if (file.Length > MaxFileSizeBytes)
                throw new MediaValidationException("File size exceeds 100MB limit.");

            var mediaFolder = mediaType == "Image" ? "images" : "videos";
            var uploadPath = Path.Combine(_env.WebRootPath, "media", mediaFolder);
            Directory.CreateDirectory(uploadPath);

            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var fullPath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return new Media
            {
                FileName = file.FileName,
                FilePath = $"~/media/{mediaFolder}/{fileName}",
                MediaType = mediaType,
                FileExtension = fileExtension,
                FileSizeBytes = file.Length,
                Description = description ?? string.Empty,
                UploadedDate = DateTime.UtcNow,
                IsActive = true
            };
        }

        public void DeleteFile(Media media)
        {
            var relativePath = media.FilePath.Replace("~/", "");
            var fullPath = Path.Combine(_env.WebRootPath, relativePath);
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}
