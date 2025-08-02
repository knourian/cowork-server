namespace CoWork.Core.Domain.Common.Models.Settings;

public class JwtConfig
{
    public string Secret { get; set; }
    public int AccessTokenExpirationMinutes { set; get; }
    public int RefreshTokenExpirationMinutes { set; get; }
    public bool AllowMultipleLoginsFromTheSameUser { set; get; }
    public bool AllowSignOutAllUserActiveClients { set; get; }
}