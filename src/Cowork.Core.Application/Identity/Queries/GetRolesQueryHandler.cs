using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Core.Domain.Identity.Queries;

namespace CoWork.Core.Application.Identity.Queries;
public class GetRolesQueryHandler : QueryHandler<GetRolesQuery, Response<IList<RoleAndUsersCountDto>>>
{
    private readonly IApplicationRoleManager _roleManager;

    public GetRolesQueryHandler(IApplicationRoleManager roleManager)
    {
        _roleManager = roleManager;
    }

    public override Task<Response<IList<RoleAndUsersCountDto>>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        var query = _roleManager.GetAllCustomRolesAndUsersCountList();
        var response = Response<IList<RoleAndUsersCountDto>>.Success(query);

        return Task.FromResult(response);
    }
}
