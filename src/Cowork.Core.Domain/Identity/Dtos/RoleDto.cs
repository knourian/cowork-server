using CoWork.Core.Domain.Identity.Entities.Roles;

namespace CoWork.Core.Domain.Identity.Dtos;
public class RoleDto
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public static RoleDto FromRole(Role role)
    {
        return new RoleDto { Id = role.Id, Description = role.Description, Name = role.Name };
    }
}
