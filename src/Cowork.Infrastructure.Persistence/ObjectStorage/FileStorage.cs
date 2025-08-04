using CoWork.Core.Domain.Common.Models.Settings;
using CoWork.Framework.ObjectStorage.Contracts;
using CoWork.Framework.ObjectStorage.Models;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using MimeTypes;

using static CoWork.Framework.Helpers.PathHelper;

namespace CoWork.Infrastructure.Persistence.ObjectStorage;
public class FileStorage : IFileStorage
{
    private readonly ILogger<FileStorage> _logger;
    private readonly FileStorageConfig _siteSettings;

    public FileStorage(ILogger<FileStorage> logger, IOptionsMonitor<SiteSetting> siteSettings)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _siteSettings = siteSettings.CurrentValue.FileStorageConfig;

    }

    public async Task DeleteFileAsync(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("File path cannot be null or empty.", nameof(path));

        if (!_siteSettings.UseLocalFileStorage)
            throw new InvalidOperationException("Local file storage is not enabled in configuration.");

        var basePath = NormalizeBasePath(_siteSettings.LocalStorageBasePath);
        var fullPath = Path.Combine(basePath, path);

        try
        {
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                _logger.LogInformation("File deleted at path: {FullPath}", fullPath);
            }
            else
            {
                _logger.LogWarning("File not found at path: {FullPath}", fullPath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete file at path: {FullPath}", fullPath);
            throw;
        }

        await Task.CompletedTask;
    }

    public async Task<(FileMetadata, MemoryStream)> DownloadFileAsync(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("File path cannot be null or empty.", nameof(path));

        if (!_siteSettings.UseLocalFileStorage)
            throw new InvalidOperationException("Local file storage is not enabled in configuration.");

        var basePath = NormalizeBasePath(_siteSettings.LocalStorageBasePath);
        var fullPath = Path.Combine(basePath, path);

        try
        {
            if (!File.Exists(fullPath))
            {
                _logger.LogWarning("File not found at path: {FullPath}", fullPath);
                return (null, null);
            }

            var fileInfo = new FileInfo(fullPath);
            var metadata = new FileMetadata
            {
                Name = fileInfo.Name,
                Extension = fileInfo.Extension,
                ContentType = MimeTypeMap.GetMimeType(fileInfo.Extension) ?? "application/octet-stream",
                Src = fullPath,
                Size = fileInfo.Length,
                Created = fileInfo.CreationTimeUtc,
                LastModified = fileInfo.LastWriteTimeUtc
            };

            var memoryStream = new MemoryStream();
            using (var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
            {
                await fileStream.CopyToAsync(memoryStream);
            }
            memoryStream.Position = 0;

            _logger.LogInformation("File downloaded: {FullPath}", fullPath);
            return (metadata, memoryStream);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to download file: {FullPath}", fullPath);
            throw;
        }
    }

    public async Task<FileBatchResult> DownloadFilesAsync(IEnumerable<string> paths)
    {
        var result = new FileBatchResult
        {
            Metadata = new List<FileMetadata>(),
            MemoryStreams = new List<MemoryStream>(),
            Errors = new List<string>(),
            Success = true
        };

        if (paths == null)
        {
            result.Success = false;
            result.Errors.Add("File paths cannot be null.");
            return result;
        }

        foreach (var path in paths)
        {
            try
            {
                var (metadata, memoryStream) = await DownloadFileAsync(path);
                if (metadata != null && memoryStream != null)
                {
                    result.Metadata.Add(metadata);
                    result.MemoryStreams.Add(memoryStream);
                }
                else
                {
                    result.Success = false;
                    result.Errors.Add($"File not found: {path}");
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Errors.Add($"Failed to download file '{path}': {ex.Message}");
                _logger.LogError(ex, "Failed to download file in batch: {Path}", path);
            }
        }

        return result;
    }

    public async Task<FileMetadata> GetFileMetadataAsync(string path, int? version = null)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("File path cannot be null or empty.", nameof(path));

        if (!_siteSettings.UseLocalFileStorage)
            throw new InvalidOperationException("Local file storage is not enabled in configuration.");

        var basePath = NormalizeBasePath(_siteSettings.LocalStorageBasePath);
        var fullPath = Path.Combine(basePath, path);

        try
        {
            if (!File.Exists(fullPath))
            {
                _logger.LogWarning("File not found at path: {FullPath}", fullPath);
                return null;
            }

            var fileInfo = new FileInfo(fullPath);
            var metadata = new FileMetadata
            {
                Name = fileInfo.Name,
                Extension = fileInfo.Extension,
                ContentType = MimeTypeMap.GetMimeType(fileInfo.Extension) ?? "application/octet-stream",
                Src = fullPath,
                Size = fileInfo.Length,
                Created = fileInfo.CreationTimeUtc,
                LastModified = fileInfo.LastWriteTimeUtc
            };

            _logger.LogInformation("File metadata retrieved: {FullPath}", fullPath);
            return await Task.FromResult(metadata);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get file metadata: {FullPath}", fullPath);
            throw;
        }
    }

    public async Task RenameFileAsync(string path, string newPath)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Source file path cannot be null or empty.", nameof(path));
        if (string.IsNullOrWhiteSpace(newPath))
            throw new ArgumentException("New file path cannot be null or empty.", nameof(newPath));

        if (!_siteSettings.UseLocalFileStorage)
            throw new InvalidOperationException("Local file storage is not enabled in configuration.");

        var basePath = NormalizeBasePath(_siteSettings.LocalStorageBasePath);
        var fullSourcePath = Path.Combine(basePath, path);
        var fullNewPath = Path.Combine(basePath, newPath);

        try
        {
            if (!File.Exists(fullSourcePath))
            {
                _logger.LogWarning("Source file not found at path: {FullSourcePath}", fullSourcePath);
                throw new FileNotFoundException($"Source file not found: {fullSourcePath}");
            }

            var newDirectory = Path.GetDirectoryName(fullNewPath);
            if (!Directory.Exists(newDirectory))
            {
                Directory.CreateDirectory(newDirectory);
            }

            if (File.Exists(fullNewPath))
            {
                _logger.LogWarning("Target file already exists at path: {FullNewPath}", fullNewPath);
                throw new IOException($"Target file already exists: {fullNewPath}");
            }

            File.Move(fullSourcePath, fullNewPath);
            _logger.LogInformation("File renamed from {FullSourcePath} to {FullNewPath}", fullSourcePath, fullNewPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to rename file from {FullSourcePath} to {FullNewPath}", fullSourcePath, fullNewPath);
            throw;
        }

        await Task.CompletedTask;
    }

    public async Task<FileMetadata> UploadFileAsync(FileUploadRequest request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));
        if (string.IsNullOrWhiteSpace(request.Path))
            throw new ArgumentException("File path cannot be null or empty.", nameof(request));
        if (request.FileStream == null)
            throw new ArgumentException("File stream cannot be null.", nameof(request));
        if (!_siteSettings.UseLocalFileStorage)
            throw new InvalidOperationException("Local file storage is not enabled in configuration.");

        var basePath = NormalizeBasePath(_siteSettings.LocalStorageBasePath);


        var fullPath = Path.Combine(basePath, request.Path);

        // Ensure directory exists
        var directory = Path.GetDirectoryName(fullPath);
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        try
        {
            using (var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            {
                await request.FileStream.CopyToAsync(fileStream);
            }

            var fileInfo = new FileInfo(fullPath);
            var uploadsIndex = fullPath.IndexOf("uploads\\", StringComparison.OrdinalIgnoreCase);
            var relativePath = uploadsIndex >= 0 ? fullPath.Substring(uploadsIndex) : fileInfo.Name;
            var metadata = new FileMetadata
            {
                Name = request.FileName ?? fileInfo.Name,
                Extension = fileInfo.Extension,
                ContentType = MimeTypeMap.GetMimeType(fileInfo.Extension) ?? "application/octet-stream",
                Src = relativePath,
                Size = fileInfo.Length,
                Created = fileInfo.CreationTimeUtc,
                LastModified = fileInfo.LastWriteTimeUtc
            };

            _logger.LogInformation("File uploaded: {FullPath}", fullPath);
            return metadata;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upload file: {FullPath}", fullPath);
            throw;
        }
    }

    public async Task<FileBatchResult> UploadFilesAsync(IEnumerable<FileUploadRequest> requests)
    {
        var result = new FileBatchResult
        {
            Metadata = new List<FileMetadata>(),
            Errors = new List<string>(),
            Success = true
        };

        if (requests == null)
        {
            result.Success = false;
            result.Errors.Add("File upload requests cannot be null.");
            return result;
        }

        foreach (var request in requests)
        {
            try
            {
                var metadata = await UploadFileAsync(request);
                result.Metadata.Add(metadata);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Errors.Add($"Failed to upload file '{request?.FileName ?? request?.Path}': {ex.Message}");
                _logger.LogError(ex, "Failed to upload file in batch: {FileName}", request?.FileName ?? request?.Path);
            }
        }

        return result;
    }
}