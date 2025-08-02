namespace CoWork.Core.Domain.Identity.Dtos.Requests;
public record DeleteRoleRequest
{
    public long RoleId { get; set; }
}
