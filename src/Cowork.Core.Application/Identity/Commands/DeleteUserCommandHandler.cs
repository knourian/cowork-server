using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;

namespace CoWork.Core.Application.Identity.Commands;
public class DeleteUserCommandHandler : CommandHandler<DeleteUserCommand, Response<bool>>
{
    private readonly IApplicationUserManager _userManager;
    public DeleteUserCommandHandler(IUnitOfWork unitOfWork, IApplicationUserManager userManager) : base(unitOfWork)
    {
        _userManager = userManager;
    }

    public override async Task<Response<bool>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var result = await _userManager.UpdateUserAndSecurityStampAsync(request.UserId, user => { user.IsDeleted = true; });

        if (!result.Succeeded)
        {
            return Response<bool>.Error(ErrorCode.BadRequest, result.Errors.ToErrorModelList());
        }

        return Response<bool>.Success(true);
    }
}
