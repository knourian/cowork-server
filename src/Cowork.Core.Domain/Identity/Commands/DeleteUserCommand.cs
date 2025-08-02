using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;

public record DeleteUserCommand : ICommand<Response<bool>>
{
    public DeleteUserCommand(long userId)
    {
        UserId = userId;
    }

    public long UserId { get; }
}
