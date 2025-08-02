using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Framework.Exceptions;

namespace CoWork.Core.Application.Identity.Commands;

public class LoginUserCommandHandler : CommandHandler<LoginUserCommand, Response<UserLoginResponseDto>>
{
    private readonly IApplicationUserManager _userManager;
    private readonly IApplicationSignInManager _signInManager;

    public LoginUserCommandHandler(IApplicationUserManager userManager, IApplicationSignInManager signInManager,
        IUnitOfWork unitOfWork) : base(unitOfWork)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public override async Task<Response<UserLoginResponseDto>> Handle(LoginUserCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        User user;

        if (request.UserName.IsEmail())
        {
            user = await _userManager.FindByEmailAsync(request.UserName);
        }
        else
        {
            user = await _userManager.FindByPhoneNumber(request.UserName, cancellationToken);
        }


        if (user.IsNull())
        {
            throw new NotFoundException(request.UserName);
        }

        var jwtToken = await _signInManager.SignInAndGenerateJwtToken(user, request.Password);

        var result = new UserLoginResponseDto
        {
            AccessToken = jwtToken.AccessToken,
            RefreshToken = jwtToken.RefreshToken,
            FullName = user.DisplayName,
            UserName = user.UserName
        };

        return Response<UserLoginResponseDto>.Success(result);
    }
}