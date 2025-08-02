using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;
public record ChangeUserRolesCommand : ICommand<Response<bool>>
{
    public ChangeUserRolesCommand(long userId, long[] roleIds)
    {
        UserId = userId;
        RoleIds = roleIds;
    }

    public long UserId { get; }
    public long[] RoleIds { get; }
}
