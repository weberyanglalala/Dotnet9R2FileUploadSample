using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MediaController : ControllerBase
    {
        private readonly IFileStorageService _fileStorageService;
        private readonly ILogger<MediaController> _logger;

        public MediaController(IFileStorageService fileStorageService, ILogger<MediaController> logger)
        {
            _fileStorageService = fileStorageService;
            _logger = logger;
        }

        /// <summary>
        /// Upload an MP3 file to R2 storage
        /// </summary>
        /// <param name="file">The MP3 file to upload</param>
        /// <returns>Public URL of the uploaded file</returns>
        [HttpPost("upload-mp3")]
        public async Task<IActionResult> UploadMp3([FromForm] IFormFile file)
        {
            try
            {
                // Validate file
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new { error = "No file provided" });
                }

                if (file.Length > 100 * 1024 * 1024) // 100MB limit
                {
                    return BadRequest(new { error = "File size exceeds 100MB limit" });
                }

                // Upload to R2
                using (var stream = file.OpenReadStream())
                {
                    var result = await _fileStorageService.UploadMp3Async(
                        stream,
                        file.FileName);

                    if (!result.Success)
                    {
                        _logger.LogError($"Failed to upload MP3: {result.ErrorMessage}");
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new { error = result.ErrorMessage });
                    }

                    return Ok(new
                    {
                        success = true,
                        fileName = file.FileName,
                        fileSize = file.Length,
                        publicUrl = result.PublicUrl
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception uploading MP3: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while uploading the file" });
            }
        }
    }
}
