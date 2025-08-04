using CoWork.Core.Domain.Common.Models.Settings;
using CoWork.Framework.ObjectStorage.Contracts;
using CoWork.Framework.ObjectStorage.Models;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using MimeTypes;

using static CoWork.Framework.Helpers.PathHelper;


namespace CoWork.Infrastructure.Persistence.ObjectStorage;
public class DirectoryManager : IDirectoryManager
{
    private readonly ILogger<DirectoryManager> _logger;
    private readonly FileStorageConfig _siteSettings;


    public DirectoryManager(ILogger<DirectoryManager> logger, IOptionsMonitor<SiteSetting> siteSettings)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _siteSettings = siteSettings.CurrentValue.FileStorageConfig;
    }

    public async Task CreateDirectoryAsync(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Directory path cannot be null or empty.", nameof(path));

        if (!_siteSettings.UseLocalFileStorage)
            throw new InvalidOperationException("Local file storage is not enabled in configuration.");

        // Combine base path and requested path
        var basePath = NormalizeBasePath(_siteSettings.LocalStorageBasePath);
        var fullPath = Path.Combine(basePath, path);

        try
        {
            if (!Directory.Exists(fullPath))
            {
                Directory.CreateDirectory(fullPath);
                _logger.LogInformation("Directory created at path: {FullPath}", fullPath);
            }
            else
            {
                _logger.LogInformation("Directory already exists at path: {FullPath}", fullPath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create directory at path: {FullPath}", fullPath);
            throw;
        }

        await Task.CompletedTask;
    }

    public async Task DeleteDirectoryAsync(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Directory path cannot be null or empty.", nameof(path));

        if (!_siteSettings.UseLocalFileStorage)
            throw new InvalidOperationException("Local file storage is not enabled in configuration.");

        var basePath = NormalizeBasePath(_siteSettings.LocalStorageBasePath);
        var fullPath = Path.Combine(basePath, path);

        try
        {
            if (Directory.Exists(fullPath))
            {
                Directory.Delete(fullPath, recursive: true);
                _logger.LogInformation("Directory deleted at path: {FullPath}", fullPath);
            }
            else
            {
                _logger.LogWarning("Directory not found at path: {FullPath}", fullPath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete directory at path: {FullPath}", fullPath);
            throw;
        }

        await Task.CompletedTask;
    }

    public async Task<List<FileMetadata>> ListFilesAsync(string directoryPath)
    {
        if (string.IsNullOrWhiteSpace(directoryPath))
            throw new ArgumentException("Directory path cannot be null or empty.", nameof(directoryPath));

        if (!_siteSettings.UseLocalFileStorage)
            throw new InvalidOperationException("Local file storage is not enabled in configuration.");

        var basePath = NormalizeBasePath(_siteSettings.LocalStorageBasePath);
        var fullPath = Path.Combine(basePath, directoryPath);

        var filesMetadata = new List<FileMetadata>();

        try
        {
            if (!Directory.Exists(fullPath))
            {
                _logger.LogWarning("Directory not found at path: {FullPath}", fullPath);
                return filesMetadata;
            }

            var files = Directory.GetFiles(fullPath);
            foreach (var filePath in files)
            {
                var fileInfo = new FileInfo(filePath);
                var metadata = new FileMetadata
                {
                    Name = fileInfo.Name,
                    Extension = fileInfo.Extension,
                    ContentType = MimeTypeMap.GetMimeType(fileInfo.Extension),
                    Src = filePath,
                    Size = fileInfo.Length,
                    Created = fileInfo.CreationTimeUtc,
                    LastModified = fileInfo.LastWriteTimeUtc,
                };
                filesMetadata.Add(metadata);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to list files in directory: {FullPath}", fullPath);
            throw;
        }

        return await Task.FromResult(filesMetadata);
    }

    public async Task MoveDirectoryAsync(string sourcePath, string destinationPath)
    {
        if (string.IsNullOrWhiteSpace(sourcePath))
            throw new ArgumentException("Source directory path cannot be null or empty.", nameof(sourcePath));
        if (string.IsNullOrWhiteSpace(destinationPath))
            throw new ArgumentException("Destination directory path cannot be null or empty.", nameof(destinationPath));

        if (!_siteSettings.UseLocalFileStorage)
            throw new InvalidOperationException("Local file storage is not enabled in configuration.");

        var basePath = NormalizeBasePath(_siteSettings.LocalStorageBasePath);
        var fullSourcePath = Path.Combine(basePath, sourcePath);
        var fullDestinationPath = Path.Combine(basePath, destinationPath);

        try
        {
            if (!Directory.Exists(fullSourcePath))
            {
                _logger.LogWarning("Source directory not found at path: {FullSourcePath}", fullSourcePath);
                throw new DirectoryNotFoundException($"Source directory not found: {fullSourcePath}");
            }

            if (Directory.Exists(fullDestinationPath))
            {
                _logger.LogWarning("Destination directory already exists at path: {FullDestinationPath}", fullDestinationPath);
                throw new IOException($"Destination directory already exists: {fullDestinationPath}");
            }

            Directory.Move(fullSourcePath, fullDestinationPath);
            _logger.LogInformation("Directory moved from {FullSourcePath} to {FullDestinationPath}", fullSourcePath, fullDestinationPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to move directory from {FullSourcePath} to {FullDestinationPath}", fullSourcePath, fullDestinationPath);
            throw;
        }

        await Task.CompletedTask;
    }

    public async Task RenameDirectoryAsync(string path, string newPath)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Source directory path cannot be null or empty.", nameof(path));
        if (string.IsNullOrWhiteSpace(newPath))
            throw new ArgumentException("New directory path cannot be null or empty.", nameof(newPath));

        if (!_siteSettings.UseLocalFileStorage)
            throw new InvalidOperationException("Local file storage is not enabled in configuration.");

        var basePath = NormalizeBasePath(_siteSettings.LocalStorageBasePath);
        var fullSourcePath = Path.Combine(basePath, path);
        var fullNewPath = Path.Combine(basePath, newPath);

        try
        {
            if (!Directory.Exists(fullSourcePath))
            {
                _logger.LogWarning("Source directory not found at path: {FullSourcePath}", fullSourcePath);
                throw new DirectoryNotFoundException($"Source directory not found: {fullSourcePath}");
            }

            if (Directory.Exists(fullNewPath))
            {
                _logger.LogWarning("Target directory already exists at path: {FullNewPath}", fullNewPath);
                throw new IOException($"Target directory already exists: {fullNewPath}");
            }

            Directory.Move(fullSourcePath, fullNewPath);
            _logger.LogInformation("Directory renamed from {FullSourcePath} to {FullNewPath}", fullSourcePath, fullNewPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to rename directory from {FullSourcePath} to {FullNewPath}", fullSourcePath, fullNewPath);
            throw;
        }

        await Task.CompletedTask;
    }
}
