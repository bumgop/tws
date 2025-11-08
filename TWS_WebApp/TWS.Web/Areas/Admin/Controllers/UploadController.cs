using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TWS.Web.Services;

namespace TWS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    [Route("admin/[controller]")]
    public class UploadController : Controller
    {
        private readonly IFileStorageService _storage;
        private readonly ILogger<UploadController> _logger;

        private const long MaxImageBytes = 6 * 1024 * 1024;
        private const long MaxAudioBytes = 30 * 1024 * 1024;

        public UploadController(IFileStorageService storage, ILogger<UploadController> logger)
        {
            _storage = storage;
            _logger = logger;
        }

        [HttpPost("file")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadFile(IFormFile file, string kind = "image", string category = "story")
        {                
            if (file == null || file.Length == 0) return BadRequest(new { error = "No file provided" });

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var contentType = file.ContentType;
            

            var allowedImageExt = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
            var allowedAudioExt = new[] { ".mp3", ".wav", ".ogg", ".webm", ".m4a" };

            if (kind == "image")
            {
                if (!string.IsNullOrEmpty(ext) && !allowedImageExt.Contains(ext) && !contentType.StartsWith("image/"))
                {
                    return BadRequest(new { error = "Invalid image file type" });
                }
                if (!contentType.StartsWith("image/"))
                {
                    return BadRequest(new { error = "Invalid image file type" });
                }
                if (file.Length > MaxImageBytes)
                {
                    return BadRequest(new { error = "Image file size exceeds the limit of 6 MB" });
                }
            }
            else if (kind == "audio")
            {
                if (!string.IsNullOrEmpty(ext) && !allowedAudioExt.Contains(ext) && !contentType.StartsWith("audio/"))
                {
                    return BadRequest(new { error = "Invalid audio file type" });
                }
                if (!contentType.StartsWith("audio/"))
                {
                    return BadRequest(new { error = "Invalid audio file type" });
                }
                if (file.Length > MaxAudioBytes)
                {
                    return BadRequest(new { error = "Audio file size exceeds the limit of 30 MB" });
                }
            }
            else
            {
                return BadRequest(new { error = "Invalid kind specified" });
            }

            var dateFolder = DateTime.UtcNow.ToString("yyyy/MM");
            var subfolder = category == "staff" ? $"{kind}/staff/{dateFolder}" : $"{kind}/{dateFolder}";

            try
            {
                await using var stream = file.OpenReadStream();
                
                // Validate file content by reading magic bytes
                var buffer = new byte[12];
                await stream.ReadAsync(buffer, 0, 12);
                stream.Position = 0;
                
                if (kind == "image" && !IsValidImageFile(buffer, ext))
                {
                    return BadRequest(new { error = "Invalid image file format" });
                }
                
                var publicUrl = await _storage.SaveFileAsync(stream, file.FileName, file.ContentType, subfolder, HttpContext.RequestAborted);

                return Json(new { url = publicUrl });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Upload failed");
                return StatusCode(500, new { error = "Internal server error while uploading file" });
            }
        }
        
        private static bool IsValidImageFile(byte[] buffer, string extension)
        {
            return extension switch
            {
                ".jpg" or ".jpeg" => buffer.Length >= 3 && buffer[0] == 0xFF && buffer[1] == 0xD8 && buffer[2] == 0xFF,
                ".png" => buffer.Length >= 8 && buffer[0] == 0x89 && buffer[1] == 0x50 && buffer[2] == 0x4E && buffer[3] == 0x47,
                ".gif" => buffer.Length >= 6 && buffer[0] == 0x47 && buffer[1] == 0x49 && buffer[2] == 0x46,
                ".webp" => buffer.Length >= 12 && buffer[0] == 0x52 && buffer[1] == 0x49 && buffer[2] == 0x46 && buffer[3] == 0x46 && buffer[8] == 0x57 && buffer[9] == 0x45 && buffer[10] == 0x42 && buffer[11] == 0x50,
                _ => true
            };
        }
    }
}
