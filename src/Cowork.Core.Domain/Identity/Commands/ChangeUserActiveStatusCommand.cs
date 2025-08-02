using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;
public record ChangeUserActiveStatusCommand : ICommand<Response<bool>>
{
    public ChangeUserActiveStatusCommand(long userId, bool status)
    {
        UserId = userId;
        Status = status;
    }

    public long UserId { get; }
    public bool Status { get; }
}