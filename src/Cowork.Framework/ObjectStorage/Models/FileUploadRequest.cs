namespace CoWork.Framework.ObjectStorage.Models;
public class FileUploadRequest
{
    public string Path { get; set; }
    public Stream FileStream { get; set; }
    public string ContentType { get; set; }
    public int? Version { get; set; }
    public string FileName { get; set; }
}