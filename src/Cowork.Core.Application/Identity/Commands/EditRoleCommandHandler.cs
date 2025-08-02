using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Framework.Web;

namespace CoWork.Core.Application.Identity.Commands;
public class EditRoleCommandHandler : CommandHandler<EditRoleCommand, Response<bool>>
{
    private readonly IApplicationRoleManager _roleManager;
    public EditRoleCommandHandler(IUnitOfWork unitOfWork, IApplicationRoleManager roleManager) : base(unitOfWork)
    {
        _roleManager = roleManager;
    }

    public override async Task<Response<bool>> Handle(EditRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindByIdAsync(request.Id.ToString());
        if (role.IsNull())
        {
            return Response<bool>.Error(errorCode: ErrorCode.NotFound, message: "Role Not Found");
        }

        role.Name = request.Name;
        role.Description = request.Description;

        var result = await _roleManager.UpdateAsync(role);

        if (!result.Succeeded)
        {
            return Response<bool>.Error(ErrorCode.BadRequest, result.Errors.ToErrorModelList());
        }


        var identityResult = await _roleManager.AddOrUpdateRoleClaimsAsync(role.Id,
                                                                           ConstantPolicies.DynamicPermissionClaimType,
                                                                           request.ActionIds);


        if (!identityResult.Succeeded)
        {
            return Response<bool>.Error(ErrorCode.BadRequest, result.Errors.ToErrorModelList());
        }

        return Response<bool>.Success(true);
    }
}
