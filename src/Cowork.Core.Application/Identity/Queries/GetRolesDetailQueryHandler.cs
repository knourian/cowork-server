using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Core.Domain.Identity.Queries;

namespace CoWork.Core.Application.Identity.Queries;
public class GetRolesDetailQueryHandler : QueryHandler<GetRolesDetailQuery, Response<RoleDetailResponseDto>>
{
    private readonly IApplicationRoleManager _roleManager;

    public GetRolesDetailQueryHandler(IApplicationRoleManager roleManager)
    {
        _roleManager = roleManager;
    }

    public override async Task<Response<RoleDetailResponseDto>> Handle(GetRolesDetailQuery request, CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindRoleIncludeRoleClaimsAsync(request.RoleId);

        if (role == null)
        {
            return Response<RoleDetailResponseDto>.Error(ErrorCode.NotFound, message: ErrorCode.NotFound.GetDescription());
        }

        var result = new RoleDetailResponseDto()
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            ActionIds = role.Claims.Select(x => x.ClaimValue).ToArray()
        };

        return Response<RoleDetailResponseDto>.Success(result);
    }
}
