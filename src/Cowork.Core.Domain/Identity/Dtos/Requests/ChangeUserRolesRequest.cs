namespace CoWork.Core.Domain.Identity.Dtos.Requests;
public record ChangeUserRolesRequest
{
    public long[] RoleIds { get; set; }
}
