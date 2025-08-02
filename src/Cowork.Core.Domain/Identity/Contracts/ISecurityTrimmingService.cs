using System.Security.Claims;

namespace CoWork.Core.Domain.Identity.Contracts;
public interface ISecurityTrimmingService
{
    bool CanCurrentUserAccess(string area, string controller, string action);
    bool CanUserAccess(ClaimsPrincipal user, string area, string controller, string action);
}
