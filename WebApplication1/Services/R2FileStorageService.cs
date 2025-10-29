using Amazon.S3;
using Amazon.S3.Model;
using WebApplication1.Dtos;

namespace WebApplication1.Services
{
    public class R2FileStorageService : IFileStorageService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly string _bucketName;
        private readonly string _publicUrl;

        public R2FileStorageService(IAmazonS3 s3Client, string bucketName, string publicUrl)
        {
            _s3Client = s3Client;
            _bucketName = bucketName;
            _publicUrl = publicUrl;
        }

        public async Task<FileUploadResult> UploadMp3Async(Stream fileStream, string fileName)
        {
            try
            {
                // Validate file extension
                if (!fileName.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
                {
                    return new FileUploadResult
                    {
                        Success = false,
                        ErrorMessage = "Only MP3 files are allowed"
                    };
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
                    CannedACL = S3CannedACL.PublicRead,
                    // https://github.com/aws/aws-sdk-kotlin/issues/949
                    DisablePayloadSigning = true
                };

                await _s3Client.PutObjectAsync(putRequest);

                // Generate public URL
                var publicUrl = $"{_publicUrl.TrimEnd('/')}/{fileKey}";

                return new FileUploadResult
                {
                    Success = true,
                    PublicUrl = publicUrl
                };
            }
            catch (AmazonS3Exception ex)
            {
                return new FileUploadResult
                {
                    Success = false,
                    ErrorMessage = $"S3 error: {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                return new FileUploadResult
                {
                    Success = false,
                    ErrorMessage = $"Error uploading file: {ex.Message}"
                };
            }
        }
    }
}
