namespace WebApplication1.Dtos
{
    public class FileUploadResult
    {
        public bool Success { get; set; }
        public string? PublicUrl { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
