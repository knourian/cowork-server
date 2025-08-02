namespace CoWork.Web.Api.Models;

public class FileBatchUploadRequestModel
{
    public string Path { get; set; }
    public List<IFormFile> Files { get; set; }
    public int? Version { get; set; }
}
