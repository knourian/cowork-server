using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;
public record ChangeUserLockoutCommand : ICommand<Response<bool>>
{
    public ChangeUserLockoutCommand(long userId, bool status)
    {
        UserId = userId;
        Status = status;
    }

    public long UserId { get; }
    public bool Status { get; }
}