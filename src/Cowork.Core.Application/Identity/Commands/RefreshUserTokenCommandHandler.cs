using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Framework.Exceptions;

namespace CoWork.Core.Application.Identity.Commands;

public class RefreshUserTokenCommandHandler : CommandHandler<RefreshUserTokenCommand, Response<UserLoginResponseDto>>
{
    private readonly ITokenStore _tokenStore;
    private readonly ITokenFactoryService _tokenFactoryService;

    public RefreshUserTokenCommandHandler(IUnitOfWork unitOfWork, ITokenStore tokenStore, ITokenFactoryService tokenFactoryService) : base(unitOfWork)
    {
        _tokenStore = tokenStore;
        _tokenFactoryService = tokenFactoryService;
    }

    public override async Task<Response<UserLoginResponseDto>> Handle(RefreshUserTokenCommand request,
        CancellationToken cancellationToken)
    {
        if (request.RefreshToken.IsNullOrWhiteSpace())
        {
            throw new BadRequestException("Refresh Token is not set.");
        }

        var token = await _tokenStore.FindTokenAsync(request.RefreshToken);
        if (token == null)
        {
            throw new UnauthorizedException("This is not our token!");
        }
        var resultToken = await _tokenFactoryService.CreateJwtTokensAsync(token.User);

        var newRefreshToken = _tokenFactoryService.GetRefreshTokenSerial(request.RefreshToken);

        await _tokenStore.AddUserTokenAsync(token.User, resultToken.RefreshTokenSerial, resultToken.AccessToken, newRefreshToken);

        var result = new UserLoginResponseDto
        {
            AccessToken = resultToken.AccessToken,
            RefreshToken = resultToken.RefreshToken,
            FullName = token.User.DisplayName,
            UserName = token.User.UserName
        };

        return Response<UserLoginResponseDto>.Success(result);
    }
}