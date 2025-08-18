namespace CoWork.Core.Domain.Common.Models.Settings;

public class SiteSetting
{
    public AdminUserSeed AdminUserSeed { get; set; }
    public JwtConfig JwtConfig { get; set; }
    public ConnectionStrings ConnectionStrings { get; set; }
    public CachingConfig CachingConfig { get; set; }
    public FileStorageConfig FileStorageConfig { get; set; }

    public MeetingRoomConfig MeetingRoomConfig { get; set; }
}