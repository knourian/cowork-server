using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;

public record RefreshUserTokenCommand : ICommand<Response<UserLoginResponseDto>>
{
    public string RefreshToken { get; set; }
}