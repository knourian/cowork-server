using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;

namespace CoWork.Core.Application.Identity.Commands;
public class EditUserCommandHandler : CommandHandler<EditUserCommand, Response<bool>>
{
    private readonly IApplicationUserManager _userManager;
    public EditUserCommandHandler(IUnitOfWork unitOfWork, IApplicationUserManager userManager) : base(unitOfWork)
    {
        _userManager = userManager;
    }

    public override async Task<Response<bool>> Handle(EditUserCommand request, CancellationToken cancellationToken)
    {
        var identityResult = await _userManager.UpdateUserAndSecurityStampAsync(
            request.Id,
            user =>
            {
                user.UserName = request.UserName;
                user.PhoneNumber = request.PhoneNumber;
                user.Email = request.Email;
                user.FirstName = request.FirstName;
                user.LastName = request.LastName;
                user.IsActive = request.IsActive;

            });

        if (!identityResult.Succeeded)
        {
            return Response<bool>.Error(ErrorCode.BadRequest, identityResult.Errors.ToErrorModelList());
        }

        var result = await _userManager.AddOrUpdateUserRolesAsync(request.Id, request.RoleIds);

        if (!result.Succeeded)
        {
            return Response<bool>.Error(ErrorCode.BadRequest, result.Errors.ToErrorModelList());
        }

        return Response<bool>.Success(true);
    }
}