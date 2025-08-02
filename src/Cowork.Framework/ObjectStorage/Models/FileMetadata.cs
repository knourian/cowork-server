namespace CoWork.Framework.ObjectStorage.Models;
public class FileMetadata
{
    public string Name { get; set; }
    public string Extension { get; set; }
    public string ContentType { get; set; }
    public string Src { get; set; }
    public long Size { get; set; }
    public DateTime Created { get; set; }
    public DateTime LastModified { get; set; }
}
