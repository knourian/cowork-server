using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Framework.Exceptions;

namespace CoWork.Core.Application.Identity.Commands;

public class LogoutUserCommandHandler : CommandHandler<LogoutUserCommand, Response<bool>>
{
    private readonly IApplicationSignInManager _signInManager;
    private readonly IApplicationUserManager _userManager;
    private readonly ITokenStore _tokenStore;

    public LogoutUserCommandHandler(IApplicationSignInManager signInManager, IUnitOfWork unitOfWork, ITokenStore tokenStore, IApplicationUserManager userManager) : base(unitOfWork)
    {
        _signInManager = signInManager;
        _tokenStore = tokenStore;
        _userManager = userManager;
    }

    public override async Task<Response<bool>> Handle(LogoutUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);

        if (user.IsNull())
        {
            throw new NotFoundException();
        }

        await _tokenStore.RevokeUserBearerTokensAsync(request.UserId, request.RefreshToken);

        await _signInManager.SignOutAsync();

        await _userManager.UpdateSecurityStampAsync(user);

        return Response<bool>.Success(true);
    }
}