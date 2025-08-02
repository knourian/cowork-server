using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;
public record DeleteRoleCommand : ITransactionalCommand<Response<bool>>
{
    public DeleteRoleCommand(long roleId)
    {
        RoleId = roleId;
    }

    public long RoleId { get; }
}
