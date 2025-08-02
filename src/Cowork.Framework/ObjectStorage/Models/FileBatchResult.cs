namespace CoWork.Framework.ObjectStorage.Models;
/// <summary>
/// Result model for batch file operations.
/// </summary>
public class FileBatchResult
{
    // Metadata for successfully handled files
    public List<FileMetadata> Metadata { get; set; } = new List<FileMetadata>();

    // For download batches, this holds the MemoryStreams for files
    public List<MemoryStream> MemoryStreams { get; set; } = new List<MemoryStream>();

    // Indicates if the operation was successful
    public bool Success { get; set; }

    // List of errors encountered during the operation
    public List<string> Errors { get; set; } = new List<string>();
}