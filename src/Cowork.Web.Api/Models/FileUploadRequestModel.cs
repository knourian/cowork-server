namespace CoWork.Web.Api.Models;

public class FileUploadRequestModel
{
    public string Path { get; set; }
    public int Version { get; set; } = 1;
    public IFormFile File { get; set; }

}
