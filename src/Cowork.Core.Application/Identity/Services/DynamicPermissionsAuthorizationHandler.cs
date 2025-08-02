using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos;

namespace CoWork.Core.Application.Identity.Services;

class DynamicPermissionsAuthorizationHandler : AuthorizationHandler<DynamicPermissionRequirement>
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ISecurityTrimmingService _securityTrimmingService;

    public DynamicPermissionsAuthorizationHandler(IHttpContextAccessor httpContextAccessor, ISecurityTrimmingService securityTrimmingService)
    {
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        _securityTrimmingService = securityTrimmingService ?? throw new ArgumentNullException(nameof(securityTrimmingService));
    }

    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, DynamicPermissionRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(context);

        var routeData = _httpContextAccessor.HttpContext?.GetRouteData();

        var areaName = routeData?.Values["area"]?.ToString();
        var area = areaName.IsNullOrWhiteSpace() ? string.Empty : areaName;

        var controllerName = routeData?.Values["controller"]?.ToString();
        var controller = controllerName.IsNullOrWhiteSpace() ? string.Empty : controllerName;

        var actionName = routeData?.Values["action"]?.ToString();
        var action = actionName.IsNullOrWhiteSpace() ? string.Empty : actionName;


        if (_securityTrimmingService.CanCurrentUserAccess(area, controller, action))
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail();
        }


        return Task.CompletedTask;
    }
}
