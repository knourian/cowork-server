using CoWork.Framework.ObjectStorage.Models;

namespace CoWork.Framework.ObjectStorage.Contracts;

/// <summary>
/// Interface for managing directories in the file storage system.
/// </summary>
public interface IDirectoryManager
{
    Task CreateDirectoryAsync(string path);
    Task DeleteDirectoryAsync(string path);
    Task RenameDirectoryAsync(string path, string newPath);
    Task MoveDirectoryAsync(string sourcePath, string destinationPath);
    Task<List<FileMetadata>> ListFilesAsync(string directoryPath);
}
