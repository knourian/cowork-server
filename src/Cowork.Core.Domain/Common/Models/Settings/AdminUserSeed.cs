namespace CoWork.Core.Domain.Common.Models.Settings;

public class AdminUserSeed
{
    public string Username { get; set; }
    public string Password { get; set; }
    public string Email { get; set; }
    public string RoleName { get; set; }
    public bool NeedSeed { get; set; }
}