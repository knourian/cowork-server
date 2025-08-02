using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Framework.Exceptions;

namespace CoWork.Core.Application.Identity.Commands;

public class ChangePasswordCommandHandler : CommandHandler<ChangePasswordCommand, Response<bool>>
{
    private readonly IApplicationUserManager _userManager;
    private readonly ITokenStore _tokenStore;

    public ChangePasswordCommandHandler(IUnitOfWork unitOfWork, IApplicationUserManager userManager, ITokenStore tokenStore) : base(unitOfWork)
    {
        _userManager = userManager;
        _tokenStore = tokenStore;
    }

    public override async Task<Response<bool>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        if (!request.NewPassword.Equals(request.ConfirmPassword, StringComparison.Ordinal))
        {
            return Response<bool>.Error(ErrorCode.ValidationError,
                [new ErrorModel("New password and confirm password are not the same.")]);
        }

        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user.IsNull())
        {
            throw new NotFoundException();
        }

        var identityResult = await _userManager.ChangePasswordAsync(user, request.OldPassword, request.NewPassword);

        if (!identityResult.Succeeded)
        {
            return Response<bool>.Error(ErrorCode.BadRequest, [new ErrorModel(identityResult.DumpErrors())]);
        }
        await _userManager.UpdateSecurityStampAsync(user);

        await _tokenStore.RevokeUserBearerTokensAsync(request.UserId);

        return Response<bool>.Success(true);
    }
}