namespace WebApplication1.Settings
{
    public class R2Settings
    {
        public const string SectionName = "R2";

        public string AccessKeyId { get; set; } = string.Empty;
        public string SecretAccessKey { get; set; } = string.Empty;
        public string EndpointUrl { get; set; } = string.Empty;
        public string BucketName { get; set; } = "media";
        public string PublicUrl { get; set; } = string.Empty;
    }
}
