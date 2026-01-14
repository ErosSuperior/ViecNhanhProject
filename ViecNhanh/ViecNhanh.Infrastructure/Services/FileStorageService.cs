using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ViecNhanh.Application.Interfaces.Services;

namespace ViecNhanh.Infrastructure.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<FileStorageService> _logger;
        private readonly string _storagePath;

        public FileStorageService(IConfiguration configuration, ILogger<FileStorageService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _storagePath = configuration["FileStorage:LocalPath"] ?? "wwwroot/uploads";
            
            // Ensure directory exists
            if (!Directory.Exists(_storagePath))
            {
                Directory.CreateDirectory(_storagePath);
            }
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, string folder)
        {
            var folderPath = Path.Combine(_storagePath, folder);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
            var filePath = Path.Combine(folderPath, uniqueFileName);

            using (var fileStreamDest = new FileStream(filePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(fileStreamDest);
            }

            // Return relative URL
            var relativeUrl = $"/uploads/{folder}/{uniqueFileName}";
            _logger.LogInformation($"File uploaded: {relativeUrl}");
            
            return relativeUrl;
        }

        public async Task<string> UploadImageAsync(Stream imageStream, string fileName, string folder)
        {
            // TODO: Add image validation and compression
            return await UploadFileAsync(imageStream, fileName, "image/*", folder);
        }

        public async Task<bool> DeleteFileAsync(string fileUrl)
        {
            try
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), fileUrl.TrimStart('/'));
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    _logger.LogInformation($"File deleted: {fileUrl}");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting file: {fileUrl}");
                return false;
            }
        }

        public async Task<string> GetSignedUrlAsync(string fileUrl, int expiryMinutes = 60)
        {
            // For local storage, just return the URL
            // TODO: Implement signed URLs for cloud storage (Azure Blob, S3)
            await Task.CompletedTask;
            return fileUrl;
        }

        public async Task<bool> FileExistsAsync(string fileUrl)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), fileUrl.TrimStart('/'));
            return await Task.FromResult(File.Exists(filePath));
        }
    }
}
