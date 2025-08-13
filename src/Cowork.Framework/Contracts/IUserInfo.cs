using System.Security.Claims;

namespace CoWork.Framework.Contracts;

public interface IUserInfo
{
    ClaimsPrincipal CurrentUser { get; }
    long? UserId { get; }
    string UserIdString { get; }
    string UserIp { get; }
    string UserAgent { get; }
    string GetClaim(string claimType);
    bool IsActive { get; }
}