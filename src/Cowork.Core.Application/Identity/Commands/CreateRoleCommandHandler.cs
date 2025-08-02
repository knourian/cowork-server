using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Entities.Roles;
using CoWork.Framework.Web;

namespace CoWork.Core.Application.Identity.Commands;
public class CreateRoleCommandHandler : CommandHandler<CreateRoleCommand, Response<bool>>
{
    private readonly IApplicationRoleManager _roleManager;
    public CreateRoleCommandHandler(IUnitOfWork unitOfWork, IApplicationRoleManager roleManager) : base(unitOfWork)
    {
        _roleManager = roleManager;
    }

    public override async Task<Response<bool>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = new Role(request.Name);

        var result = await _roleManager.CreateAsync(role);

        if (!result.Succeeded)
        {
            return Response<bool>.Error(ErrorCode.BadRequest, result.Errors.ToErrorModelList());
        }

        var identityResult = await _roleManager.AddOrUpdateRoleClaimsAsync(
            role.Id,
            ConstantPolicies.DynamicPermissionClaimType,
            request.ActionIds);


        if (!identityResult.Succeeded)
        {
            return Response<bool>.Error(ErrorCode.BadRequest, result.Errors.ToErrorModelList());
        }

        return Response<bool>.Success(true);
    }
}
