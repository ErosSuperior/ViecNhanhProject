using System.IO;
using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Services
{
    public interface IFileStorageService
    {
        Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, string folder);
        Task<string> UploadImageAsync(Stream imageStream, string fileName, string folder);
        Task<bool> DeleteFileAsync(string fileUrl);
        Task<string> GetSignedUrlAsync(string fileUrl, int expiryMinutes = 60);
        Task<bool> FileExistsAsync(string fileUrl);
    }
}
