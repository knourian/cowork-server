using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Core.Domain.Identity.Dtos.Requests;
using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Core.Domain.Identity.Queries;
using CoWork.Core.Domain.Identity.Validators;
using CoWork.Framework.Web;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoWork.Web.Api.Controllers.V1.Identity;

[ApiController]
[Authorize]
[Route("api/v1/identity/account")]
public class AccountController : BaseController
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<Response<UserLoginResponseDto>> Login(LoginRequest model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        var command = new LoginUserCommand { UserName = model.UserName, Password = model.Password };

        var result = await Mediator.Send(command, cancellationToken);

        return result;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<BoolResponse> Register([FromForm] RegisterRequest model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);
        var validator = new UserRegisterValidator();

        var validationResult = await validator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return BoolResponse.Error(ErrorCode.ValidationError, validationResult.Errors.ToErrorModel());
        }


        var command = new RegisterUserCommand
        {
            Mobile = model.Mobile,
            Email = model.Email,
            Password = model.Password,
            Name = model.Name,
            LastName = model.LastName,
            DateOfBirth = model.DateOfBirth,
            NationalCode = model.NationalCode,
            File = model.File
        };
        var result = await Mediator.Send(command, cancellationToken);

        return result;
    }


    [AllowAnonymous]
    [HttpPost("otp")]
    public async Task<Response<OtpResponse>> Otp(OtpRequest model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        var validator = new OtpRequestValidator();

        var validationResult = await validator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return Response<OtpResponse>.Error(ErrorCode.ValidationError, validationResult.Errors.ToErrorModel());
        }

        var command = new OtpCommand { Mobile = model.Mobile, Email = model.Email };

        var result = await Mediator.Send(command, cancellationToken);

        return result;
    }

    [AllowAnonymous]
    [HttpPost("otp-confirm")]
    public async Task<BoolResponse> OtpConfirm(OtpConfirmRequest model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        var validator = new OtpConfirmRequestValidator();

        var validationResult = await validator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return BoolResponse.Error(ErrorCode.ValidationError, validationResult.Errors.ToErrorModel());
        }
        var command = new OtpConfirmCommand { Mobile = model.Mobile, OtpCode = model.OtpCode, Email = model.Email };
        var result = await Mediator.Send(command, cancellationToken);
        return result;
    }

    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<Response<UserLoginResponseDto>> RefreshToken(RefreshTokenRequest model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        var command = new RefreshUserTokenCommand { RefreshToken = model.RefreshToken };

        var result = await Mediator.Send(command, cancellationToken);

        return result;
    }

    [HttpPost("logout")]
    public async Task<BoolResponse> Logout(string refreshToken, CancellationToken cancellationToken)
    {
        var command = new LogoutUserCommand { RefreshToken = refreshToken, UserId = UserInfo.UserIdString };

        var result = await Mediator.Send(command, cancellationToken);

        return result;
    }

    [HttpPost("change-password")]
    public async Task<BoolResponse> ChangePassword(ChangePasswordRequest model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        var command = new ChangePasswordCommand
        {
            OldPassword = model.OldPassword,
            NewPassword = model.NewPassword,
            ConfirmPassword = model.ConfirmPassword,
            UserId = UserInfo.UserIdString
        };

        var result = await Mediator.Send(command, cancellationToken);

        return result;
    }

    [HttpGet("profile")]
    [DisplayName("User Profile")]
    public async Task<Response<UserProfileDto>> GetProfile(CancellationToken cancellationToken)
    {
        var query = new GetUserProfileQuery { User = UserInfo, UserId = UserInfo.UserIdString };
        var result = await Mediator.Send(query, cancellationToken);
        return result;
    }

    [HttpPost("avatar")]
    [DisplayName("User Avatar")]
    public async Task<BoolResponse> UploadAvatar([FromForm] UploadAvatarRequest model, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);
        var command = new UploadUserAvatarCommand
        {
            UserId = UserInfo.UserId.Value,
            Avatar = model.Avatar
        };
        var result = await Mediator.Send(command, cancellationToken);
        return result;
    }
}