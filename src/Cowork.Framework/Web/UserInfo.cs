using System.Security.Claims;

using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Framework.Contracts;

using Microsoft.AspNetCore.Http;

namespace CoWork.Framework.Web;

public class UserInfo : IUserInfo, ITransientLifetime
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserInfo(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public ClaimsPrincipal CurrentUser => _httpContextAccessor.HttpContext?.User;
    public long? UserId => CurrentUser.GetUserId();

    public string UserIdString => UserId.ToString();

    public string UserIp => _httpContextAccessor.HttpContext?.Request.Headers.UserAgent;
    public string UserAgent => _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
    public string GetClaim(string claimType) => CurrentUser.Identity.GetUserClaimValue(claimType);

    public bool IsActive
    {
        get
        {
            var activeClaim = GetClaim("active");
            return bool.TryParse(activeClaim, out var isActive) && isActive;
        }
    }
}