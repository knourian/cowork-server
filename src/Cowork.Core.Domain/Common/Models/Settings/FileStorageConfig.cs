namespace CoWork.Core.Domain.Common.Models.Settings;
public class FileStorageConfig
{
    public bool UseLocalFileStorage { get; set; }
    public string LocalStorageBasePath { get; set; }
}
