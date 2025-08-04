using System.Text;

using CoWork.Core.Domain.Common.Models.Settings;
using CoWork.Framework.ObjectStorage.Models;
using CoWork.Infrastructure.Persistence.ObjectStorage;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Moq;

using Shouldly;

namespace CoWork.Infrastructure.Tests.ObjectStorage;
public class FileStorageTests
{
    private readonly Mock<ILogger<FileStorage>> _loggerMock;
    private readonly Mock<IOptionsMonitor<SiteSetting>> _siteSettingsMock;
    private readonly FileStorageConfig _config;
    private readonly FileStorage _fileStorage;

    public FileStorageTests()
    {
        _loggerMock = new Mock<ILogger<FileStorage>>();
        _config = new FileStorageConfig
        {
            UseLocalFileStorage = true,
            LocalStorageBasePath = Path.GetTempPath()
        };
        var siteSetting = new SiteSetting { FileStorageConfig = _config };
        _siteSettingsMock = new Mock<IOptionsMonitor<SiteSetting>>();
        _siteSettingsMock.Setup(x => x.CurrentValue).Returns(siteSetting);

        _fileStorage = new FileStorage(_loggerMock.Object, _siteSettingsMock.Object);
    }

    [Fact]
    public async Task DeleteFileAsync_ShouldThrowArgumentException_WhenPathIsNullOrEmpty()
    {
        await Should.ThrowAsync<ArgumentException>(() => _fileStorage.DeleteFileAsync(null));
        await Should.ThrowAsync<ArgumentException>(() => _fileStorage.DeleteFileAsync(""));
    }

    [Fact]
    public async Task UploadFileAsync_ShouldThrowArgumentNullException_WhenRequestIsNull()
    {
        await Should.ThrowAsync<ArgumentNullException>(() => _fileStorage.UploadFileAsync(null));
    }

    [Fact]
    public async Task UploadFileAsync_ShouldThrowArgumentException_WhenPathIsNullOrEmpty()
    {
        var req = new FileUploadRequest { Path = null, FileStream = new MemoryStream() };
        await Should.ThrowAsync<ArgumentException>(() => _fileStorage.UploadFileAsync(req));
    }

    [Fact]
    public async Task UploadFileAsync_ShouldThrowArgumentException_WhenFileStreamIsNull()
    {
        var req = new FileUploadRequest { Path = "test.txt", FileStream = null };
        await Should.ThrowAsync<ArgumentException>(() => _fileStorage.UploadFileAsync(req));
    }

    [Fact]
    public async Task DownloadFileAsync_ShouldThrowArgumentException_WhenPathIsNullOrEmpty()
    {
        await Should.ThrowAsync<ArgumentException>(() => _fileStorage.DownloadFileAsync(null));
        await Should.ThrowAsync<ArgumentException>(() => _fileStorage.DownloadFileAsync(""));
    }

    [Fact]
    public async Task GetFileMetadataAsync_ShouldThrowArgumentException_WhenPathIsNullOrEmpty()
    {
        await Should.ThrowAsync<ArgumentException>(() => _fileStorage.GetFileMetadataAsync(null));
        await Should.ThrowAsync<ArgumentException>(() => _fileStorage.GetFileMetadataAsync(""));
    }

    [Fact]
    public async Task RenameFileAsync_ShouldThrowArgumentException_WhenPathIsNullOrEmpty()
    {
        await Should.ThrowAsync<ArgumentException>(() => _fileStorage.RenameFileAsync(null, "new.txt"));
        await Should.ThrowAsync<ArgumentException>(() => _fileStorage.RenameFileAsync("old.txt", null));
        await Should.ThrowAsync<ArgumentException>(() => _fileStorage.RenameFileAsync("", "new.txt"));
        await Should.ThrowAsync<ArgumentException>(() => _fileStorage.RenameFileAsync("old.txt", ""));
    }

    private string CreateTempFile(string fileName, string content = "Hello World")
    {
        var tempPath = Path.Combine(_config.LocalStorageBasePath, fileName);
        var dir = Path.GetDirectoryName(tempPath);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        File.WriteAllText(tempPath, content);
        return tempPath;
    }

    [Fact]
    public async Task UploadFileAsync_ShouldUploadFileSuccessfully()
    {
        var fileName = $"upload_{Guid.NewGuid()}.txt";
        var filePath = Path.Combine("testfiles", fileName);
        var fileContent = "Test upload content";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(fileContent));

        var request = new FileUploadRequest
        {
            Path = filePath,
            FileStream = stream,
            FileName = fileName
        };

        var metadata = await _fileStorage.UploadFileAsync(request);

        metadata.ShouldNotBeNull();
        metadata.Name.ShouldBe(fileName);
        metadata.Size.ShouldBe(fileContent.Length);

        // Clean up
        File.Delete(Path.Combine(_config.LocalStorageBasePath, filePath));
    }

    [Fact]
    public async Task DownloadFileAsync_ShouldReturnFileContentAndMetadata()
    {
        var fileName = $"download_{Guid.NewGuid()}.txt";
        var filePath = Path.Combine("testfiles", fileName);
        var fileContent = "Test download content";
        var tempFile = CreateTempFile(filePath, fileContent);

        var (metadata, stream) = await _fileStorage.DownloadFileAsync(filePath);

        metadata.ShouldNotBeNull();
        stream.ShouldNotBeNull();
        stream.Length.ShouldBe(fileContent.Length);

        using var reader = new StreamReader(stream);
        var content = await reader.ReadToEndAsync();
        content.ShouldBe(fileContent);

        // Clean up
        File.Delete(tempFile);
    }

    [Fact]
    public async Task GetFileMetadataAsync_ShouldReturnMetadataForExistingFile()
    {
        var fileName = $"meta_{Guid.NewGuid()}.txt";
        var filePath = Path.Combine("testfiles", fileName);
        var tempFile = CreateTempFile(filePath);

        var metadata = await _fileStorage.GetFileMetadataAsync(filePath);

        metadata.ShouldNotBeNull();
        metadata.Name.ShouldBe(fileName);

        // Clean up
        File.Delete(tempFile);
    }

    [Fact]
    public async Task RenameFileAsync_ShouldRenameFileSuccessfully()
    {
        var originalName = $"rename_{Guid.NewGuid()}.txt";
        var newName = $"renamed_{Guid.NewGuid()}.txt";
        var originalPath = Path.Combine("testfiles", originalName);

        var newPath = Path.Combine("testfiles", newName);

        CreateTempFile(originalPath);

        await _fileStorage.RenameFileAsync(originalPath, newPath);

        File.Exists(Path.Combine(_config.LocalStorageBasePath, newPath)).ShouldBeTrue();
        File.Exists(Path.Combine(_config.LocalStorageBasePath, originalPath)).ShouldBeFalse();

        // Clean up
        File.Delete(Path.Combine(_config.LocalStorageBasePath, newPath));
    }

    [Fact]
    public async Task DeleteFileAsync_ShouldDeleteFileSuccessfully()
    {
        var fileName = $"delete_{Guid.NewGuid()}.txt";
        var filePath = Path.Combine("testfiles", fileName);
        var tempFile = CreateTempFile(filePath);

        await _fileStorage.DeleteFileAsync(filePath);

        File.Exists(tempFile).ShouldBeFalse();
    }

    [Fact]
    public async Task UploadFilesAsync_ShouldUploadMultipleFilesSuccessfully()
    {
        var requests = new List<FileUploadRequest>();
        var fileNames = new List<string>();
        for (int i = 0; i < 2; i++)
        {
            var fileName = $"batch_upload_{Guid.NewGuid()}.txt";
            var filePath = Path.Combine("testfiles", fileName);
            fileNames.Add(filePath);
            var stream = new MemoryStream(Encoding.UTF8.GetBytes($"Content {i}"));
            requests.Add(new FileUploadRequest { Path = filePath, FileStream = stream, FileName = fileName });
        }

        var result = await _fileStorage.UploadFilesAsync(requests);

        result.Success.ShouldBeTrue();
        result.Metadata.Count.ShouldBe(2);

        // Clean up
        foreach (var filePath in fileNames)
            File.Delete(Path.Combine(_config.LocalStorageBasePath, filePath));
    }

    [Fact]
    public async Task DownloadFilesAsync_ShouldDownloadMultipleFilesSuccessfully()
    {
        var filePaths = new List<string>();
        for (int i = 0; i < 2; i++)
        {
            var fileName = $"batch_download_{Guid.NewGuid()}.txt";
            var filePath = Path.Combine("testfiles", fileName);
            filePaths.Add(filePath);
            CreateTempFile(filePath, $"BatchContent{i}");
        }

        var result = await _fileStorage.DownloadFilesAsync(filePaths);

        result.Success.ShouldBeTrue();
        result.Metadata.Count.ShouldBe(2);
        result.MemoryStreams.Count.ShouldBe(2);

        // Clean up
        foreach (var filePath in filePaths)
            File.Delete(Path.Combine(_config.LocalStorageBasePath, filePath));
    }
}
