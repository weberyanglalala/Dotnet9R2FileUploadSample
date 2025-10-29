using WebApplication1.Dtos;

namespace WebApplication1.Services
{
    public interface IFileStorageService
    {
        Task<FileUploadResult> UploadMp3Async(Stream fileStream, string fileName);
    }
}
