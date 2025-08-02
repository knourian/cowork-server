using CoWork.Framework.ObjectStorage.Models;

namespace CoWork.Framework.ObjectStorage.Contracts;
/// <summary>
/// Interface for managing files in the file storage system.
/// </summary>
public interface IFileStorage
{
    /// <summary>
    /// Uploads a single file to the storage system.
    /// </summary>
    /// <param name="request">The file upload request containing file details.</param>
    /// <returns>A task representing the asynchronous operation, with a result of the uploaded file's metadata.</returns>
    Task<FileMetadata> UploadFileAsync(FileUploadRequest request);

    /// <summary>
    /// Uploads multiple files in a batch to the storage system.
    /// </summary>
    /// <param name="requests">The collection of file upload requests.</param>
    /// <returns>A task representing the asynchronous operation, with a result of the batch upload result.</returns>
    Task<FileBatchResult> UploadFilesAsync(IEnumerable<FileUploadRequest> requests);

    /// <summary>
    /// Downloads a single file from the storage system.
    /// </summary>
    /// <param name="path">The path of the file to download.</param>
    /// <param name="version">The version of the file to download (optional).</param>
    /// <returns>A task representing the asynchronous operation, with a result of the file's metadata and its content as a memory stream.</returns>
    Task<(FileMetadata, MemoryStream)> DownloadFileAsync(string path, int? version = null);

    /// <summary>
    /// Downloads multiple files in a batch from the storage system.
    /// </summary>
    /// <param name="paths">The collection of file paths to download.</param>
    /// <param name="version">The version of the files to download (optional).</param>
    /// <returns>A task representing the asynchronous operation, with a result of the batch download result.</returns>
    Task<FileBatchResult> DownloadFilesAsync(IEnumerable<string> paths, int? version = null);

    /// <summary>
    /// Deletes a file from the storage system.
    /// </summary>
    /// <param name="path">The path of the file to delete.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteFileAsync(string path);

    /// <summary>
    /// Renames a file in the storage system.
    /// </summary>
    /// <param name="path">The current path of the file.</param>
    /// <param name="newPath">The new path of the file.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task RenameFileAsync(string path, string newPath);

    /// <summary>
    /// Retrieves metadata for a file in the storage system.
    /// </summary>
    /// <param name="path">The path of the file.</param>
    /// <param name="version">The version of the file (optional).</param>
    /// <returns>A task representing the asynchronous operation, with a result of the file's metadata.</returns>
    Task<FileMetadata> GetFileMetadataAsync(string path, int? version = null);
}