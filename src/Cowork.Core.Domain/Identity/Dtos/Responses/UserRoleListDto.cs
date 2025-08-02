namespace CoWork.Core.Domain.Identity.Dtos.Responses;

public class UserRoleListDto
{
    public UserRoleListDto()
    {
        Users = new List<UserDto>();
        Roles = new List<RoleDto>();
    }

    public List<UserDto> Users { get; set; }

    public List<RoleDto> Roles { get; set; }
}