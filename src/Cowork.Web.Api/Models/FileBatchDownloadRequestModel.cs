namespace CoWork.Web.Api.Models;

public class FileBatchDownloadRequestModel
{
    public List<string> Paths { get; set; }
    public int? Version { get; set; }
}