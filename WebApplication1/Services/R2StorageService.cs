using Amazon;
using Amazon.S3;
using Amazon.S3.Model;

namespace WebApplication1.Services
{
    public interface IR2StorageService
    {
        Task<(bool Success, string PublicUrl, string? ErrorMessage)> UploadMp3Async(
            Stream fileStream,
            string fileName);
    }

    public class R2StorageService : IR2StorageService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly IConfiguration _configuration;
        private readonly string _bucketName;
        private readonly string _publicUrlBase;

        public R2StorageService(IAmazonS3 s3Client, IConfiguration configuration)
        {
            _s3Client = s3Client;
            _configuration = configuration;
            _bucketName = _configuration["R2:BucketName"] ?? "media";
            _publicUrlBase = _configuration["R2:PublicUrlBase"] ?? "";
        }

        public async Task<(bool Success, string PublicUrl, string? ErrorMessage)> UploadMp3Async(
            Stream fileStream,
            string fileName)
        {
            try
            {
                // Validate file extension
                if (!fileName.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
                {
                    return (false, "", "Only MP3 files are allowed");
                }

                // Generate a unique key with timestamp
                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                var fileKey = $"media/{timestamp}_{fileName}";

                // Upload to R2
                var putRequest = new PutObjectRequest
                {
                    BucketName = _bucketName,
                    Key = fileKey,
                    InputStream = fileStream,
                    ContentType = "audio/mpeg",
                    // Make the object publicly readable
                    CannedACL = S3CannedACL.PublicRead
                };

                await _s3Client.PutObjectAsync(putRequest);

                // Generate public URL
                var publicUrl = $"{_publicUrlBase.TrimEnd('/')}/{fileKey}";

                return (true, publicUrl, null);
            }
            catch (AmazonS3Exception ex)
            {
                return (false, "", $"S3 error: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, "", $"Error uploading file: {ex.Message}");
            }
        }
    }
}
