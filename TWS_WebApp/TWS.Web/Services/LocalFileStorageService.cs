using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace TWS.Web.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<LocalFileStorageService> _logger;

        public LocalFileStorageService(IWebHostEnvironment env, ILogger<LocalFileStorageService> logger)
        {
            _env = env;
            _logger = logger;
        }

        public async Task<string> SaveFileAsync(Stream fileStream, string fileName, string contentType, string subfolder, CancellationToken ct = default)
        {
            var safeSubfolder = string.IsNullOrWhiteSpace(subfolder) ? "" : subfolder.Trim().Trim('/');
            var uploadsRoot = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");

            var folder = string.IsNullOrEmpty(safeSubfolder) ? uploadsRoot : Path.Combine(uploadsRoot, safeSubfolder);
            Directory.CreateDirectory(folder);

            var ext = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(ext))
            {
                ext = GetExtensionFromContentType(contentType) ?? "";
            }

            var finalName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(folder, finalName);

            using (var outStream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
            {
                await fileStream.CopyToAsync(outStream, ct);
            }

            var publicPath = $"/uploads/{(string.IsNullOrEmpty(safeSubfolder) ? "" : safeSubfolder + "/")}{finalName}";
            return publicPath.Replace("\\", "/");
        }

        public Task<bool> DeleteFileAsync(string publicUrl, CancellationToken ct = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(publicUrl)) return Task.FromResult(false);
                var relative = publicUrl.TrimStart('/', '\\');
                var fullPath = Path.Combine(_env.WebRootPath ?? "wwwroot", relative.Replace('/', Path.DirectorySeparatorChar));
                if ( (File.Exists(fullPath)))
                {
                    File.Delete(fullPath);
                    return Task.FromResult(true);
                }
                return Task.FromResult(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file {Url}", publicUrl);
                return Task.FromResult(false);
            }
        }

        private static string? GetExtensionFromContentType(string contentType)
        {
            if (string.IsNullOrWhiteSpace(contentType)) return null;
            contentType = contentType.Split(';')[0].Trim().ToLowerInvariant();
            return contentType switch
            {
                "image/jpeg" => ".jpg",
                "image/jpg" => ".jpg",
                "image/png" => ".png",
                "image/webp" => ".webp",
                "image/gif" => ".gif",
                "audio/mpeg" => ".mp3",
                "audio/mp3" => ".mp3",
                "audio/ogg" => ".ogg",
                "audio/wav" => ".wav",
                "audio/webm" => ".webm",
                _ => null
            };
        }
    }
}
