using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Application.Identity.Services;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;

namespace CoWork.Core.Application.Identity.Commands;

public class DeleteRoleCommandHandler : CommandHandler<DeleteRoleCommand, Response<bool>>
{
    private readonly ApplicationRoleManager _roleManager;
    public DeleteRoleCommandHandler(IUnitOfWork unitOfWork, ApplicationRoleManager roleManager) : base(unitOfWork)
    {
        _roleManager = roleManager;
    }

    public override async Task<Response<bool>> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindByIdAsync(request.RoleId.ToString());

        if (role.IsNull())
        {
            return Response<bool>.Error(ErrorCode.NotFound, message: "Role Not Found");
        }

        var result = await _roleManager.DeleteAsync(role);
        if (!result.Succeeded)
        {
            return Response<bool>.Error(ErrorCode.BadRequest, result.Errors.ToErrorModelList());
        }

        return Response<bool>.Success(true);

    }
}
