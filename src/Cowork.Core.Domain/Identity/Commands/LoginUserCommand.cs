using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;

public record LoginUserCommand : ICommand<Response<UserLoginResponseDto>>
{
    public string Password { get; init; }
    public string UserName { get; init; }
}