using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Identity.Queries;
using CoWork.Framework.AspNetCore.Mvc;
using CoWork.Framework.Web;

namespace CoWork.Core.Application.Identity.Queries;
public class GetPermissionsQueryHandler : QueryHandler<GetPermissionsQuery, Response<IList<MvcControllerDto>>>
{
    private readonly IMvcActionsDiscoveryService _mvcActionsDiscoveryService;

    public GetPermissionsQueryHandler(IMvcActionsDiscoveryService mvcActionsDiscoveryService)
    {
        _mvcActionsDiscoveryService = mvcActionsDiscoveryService;
    }

    public override Task<Response<IList<MvcControllerDto>>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
    {
        var result = _mvcActionsDiscoveryService.GetAllSecuredControllerActionsWithPolicy(ConstantPolicies.DynamicPermission).ToList();

        var response = Response<IList<MvcControllerDto>>.Success(result);

        return Task.FromResult(response);
    }
}
