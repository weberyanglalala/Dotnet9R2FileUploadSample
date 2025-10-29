using Amazon.Runtime;
using Amazon.S3;
using WebApplication1.Services;
using WebApplication1.Settings;

namespace WebApplication1.Extensions
{
    public static class WebApplicationBuilderExtensions
    {
        public static WebApplicationBuilder AddCloudflareR2(this WebApplicationBuilder builder)
        {
            builder.Services.Configure<R2Settings>(builder.Configuration.GetSection(R2Settings.SectionName));
            R2Settings r2Settings =
                builder.Configuration
                    .GetSection(R2Settings.SectionName)
                    .Get<R2Settings>() ?? throw new InvalidOperationException("R2Settings not found");
            var accessKey = r2Settings.AccessKeyId;
            var secretKey = r2Settings.SecretAccessKey;
            var endpoint = r2Settings.EndpointUrl;
            var bucket = r2Settings.BucketName;
            var publicUrl = r2Settings.PublicUrl;

            builder.Services.AddSingleton<IAmazonS3>(sp =>
            {
                var credentials = new BasicAWSCredentials(accessKey, secretKey);
                var s3Config = new AmazonS3Config()
                {
                    ServiceURL = endpoint,
                    ForcePathStyle = true,
                };
                
                return new AmazonS3Client(credentials, s3Config);
            });

            builder.Services.AddSingleton<IFileStorageService>(sp =>
            {
                var r2Client = sp.GetRequiredService<IAmazonS3>();
                return new R2FileStorageService(r2Client, bucket, publicUrl);
            });

            return builder;
        }
    }
}
