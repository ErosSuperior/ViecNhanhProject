using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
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
        private readonly Cloudinary[] _cloudAccounts;
        private readonly string[] _cloudConfigPrefixes;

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

            // Discover Cloudinary configs (Cloudinary1, Cloudinary2, ...)
            var sections = configuration.GetChildren().Where(c => c.Key.StartsWith("Cloudinary", StringComparison.OrdinalIgnoreCase)).ToList();
            _cloudConfigPrefixes = sections.Select(s => s.Key).ToArray();

            _cloudAccounts = sections.Select(s =>
            {
                try
                {
                    var cloudName = configuration[$"{s.Key}:CloudName"]; 
                    var apiKey = configuration[$"{s.Key}:ApiKey"]; 
                    var apiSecret = configuration[$"{s.Key}:ApiSecret"]; 
                    if (string.IsNullOrEmpty(cloudName) || string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiSecret))
                        return null;

                    var account = new Account(cloudName, apiKey, apiSecret);
                    return new Cloudinary(account) { Api = { Secure = true } };
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to initialize Cloudinary for config {Config}", s.Key);
                    return null;
                }
            }).Where(c => c != null).ToArray()!;

            if (_cloudAccounts.Length > 0)
            {
                _logger.LogInformation("Initialized {Count} Cloudinary account(s) for file storage.", _cloudAccounts.Length);
            }
            else
            {
                _logger.LogInformation("No Cloudinary accounts configured; falling back to local storage.");
            }
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, string folder)
        {
            // Prefer cloud upload with fallback to local
            if (_cloudAccounts != null && _cloudAccounts.Length > 0)
            {
                for (int i = 0; i < _cloudAccounts.Length; i++)
                {
                    var cloud = _cloudAccounts[i];
                    try
                    {
                        fileStream.Position = 0;
                        var uploadParams = new RawUploadParams()
                        {
                            File = new FileDescription(fileName, fileStream),
                            Folder = folder
                        };

                        var result = await cloud.UploadAsync(uploadParams);
                        if (result != null && result.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            _logger.LogInformation("Uploaded file to Cloudinary (account {Index}): {Url}", i, result.SecureUrl);
                            return result.SecureUrl?.ToString() ?? result.Url?.ToString() ?? string.Empty;
                        }

                        _logger.LogWarning("Cloudinary upload returned non-OK status for account {Index}: {Status}", i, result?.StatusCode);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Cloudinary upload failed for account {Index}. Trying next account if available.", i);
                        // try next account
                    }
                }

                _logger.LogWarning("All configured Cloudinary accounts failed. Falling back to local storage.");
            }

            // Local storage fallback
            var folderPath = Path.Combine(_storagePath, folder);
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
            var filePath = Path.Combine(folderPath, uniqueFileName);

            using (var fs = new FileStream(filePath, FileMode.Create))
            {
                fileStream.Position = 0;
                await fileStream.CopyToAsync(fs);
            }

            var relativeUrl = $"/uploads/{folder}/{uniqueFileName}";
            _logger.LogInformation("File uploaded locally: {RelativeUrl}", relativeUrl);

            return relativeUrl;
        }

        public async Task<string> UploadImageAsync(Stream imageStream, string fileName, string folder)
        {
            // For images use Cloudinary image upload to get optimized variants
            if (_cloudAccounts != null && _cloudAccounts.Length > 0)
            {
                for (int i = 0; i < _cloudAccounts.Length; i++)
                {
                    var cloud = _cloudAccounts[i];
                    try
                    {
                        imageStream.Position = 0;
                        var uploadParams = new ImageUploadParams()
                        {
                            File = new FileDescription(fileName, imageStream),
                            Folder = folder,
                            UseFilename = true,
                            UniqueFilename = false,
                            Overwrite = false
                        };

                        var result = await cloud.UploadAsync(uploadParams);
                        if (result != null && result.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            _logger.LogInformation("Uploaded image to Cloudinary (account {Index}): {Url}", i, result.SecureUrl);
                            return result.SecureUrl?.ToString() ?? result.Url?.ToString() ?? string.Empty;
                        }

                        _logger.LogWarning("Cloudinary image upload returned non-OK status for account {Index}: {Status}", i, result?.StatusCode);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Cloudinary image upload failed for account {Index}. Trying next account if available.", i);
                        // try next
                    }
                }

                _logger.LogWarning("All configured Cloudinary accounts failed for image upload. Falling back to local storage.");
            }

            // Local fallback for images
            return await UploadFileAsync(imageStream, fileName, "image/*", folder);
        }

        public async Task<bool> DeleteFileAsync(string fileUrl)
        {
            // If cloud url, attempt deletion via Cloudinary
            if (!string.IsNullOrEmpty(fileUrl) && fileUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                if (_cloudAccounts != null && _cloudAccounts.Length > 0)
                {
                    foreach (var cloud in _cloudAccounts)
                    {
                        try
                        {
                            // Cloudinary delete requires public id; use URL parsing heuristic
                            var publicId = ExtractPublicIdFromUrl(fileUrl);
                            if (string.IsNullOrEmpty(publicId)) continue;

                            var delParams = new DeletionParams(publicId);
                            var delResult = await cloud.DestroyAsync(delParams);
                            if (delResult != null && delResult.Result == "ok")
                            {
                                _logger.LogInformation("Deleted file from Cloudinary: {PublicId}", publicId);
                                return true;
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error deleting file from Cloudinary");
                        }
                    }
                }

                // If cloud deletion failed, return false
                return false;
            }

            try
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), fileUrl.TrimStart('/'));
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    _logger.LogInformation("File deleted: {FileUrl}", fileUrl);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file: {FileUrl}", fileUrl);
                return false;
            }
        }

        public async Task<string> GetSignedUrlAsync(string fileUrl, int expiryMinutes = 60)
        {
            // For cloud-hosted images, simply return the URL; for local files, return the URL
            await Task.CompletedTask;
            return fileUrl;
        }

        public async Task<bool> FileExistsAsync(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl)) return false;
            if (fileUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                // assume cloud-hosted
                return true;
            }

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), fileUrl.TrimStart('/'));
            return File.Exists(filePath);
        }

        private string? ExtractPublicIdFromUrl(string url)
        {
            try
            {
                // Cloudinary URLs usually contain /v12345/folder/name.ext or /folder/name.ext
                var uri = new Uri(url);
                var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
                // Remove version segment if present (starts with 'v' followed by digits)
                var segList = segments.ToList();
                if (segList.Count >= 2 && segList[1].StartsWith("v") && segList[1].Length > 1 && char.IsDigit(segList[1][1]))
                {
                    segList.RemoveAt(1);
                }

                // Remove extension
                var last = segList.LastOrDefault();
                if (last == null) return null;
                var publicId = string.Join('/', segList.Take(segList.Count - 1).Concat(new[] { Path.GetFileNameWithoutExtension(last) }));
                return publicId;
            }
            catch
            {
                return null;
            }
        }
    }
}
