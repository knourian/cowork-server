using CoWork.Core.Domain.Identity.Entities.Users;

namespace CoWork.Core.Domain.Identity.Dtos;
public class UserDto
{
    public long Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string UserName { get; set; }
    public string DisplayName { get; set; }
    public string Avatar { get; set; }
    public string Email { get; set; }
    public string NationalCode { get; set; }

    public string PhoneNumber { get; set; }

    public bool IsActive { get; set; }
    public DateTimeOffset? LastLoggedIn { get; set; }
    public bool LockoutEnabled { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }

    public List<RoleDto> Roles { get; set; }

    public static UserDto FromUser(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            UserName = user.UserName,
            Email = user.Email,
            Avatar = user.AvatarUrl,
            PhoneNumber = user.PhoneNumber,
            DisplayName = user.DisplayName,
            LastLoggedIn = user.LastLoggedIn,
            LockoutEnabled = user.LockoutEnabled,
            LockoutEnd = user.LockoutEnd,
            IsActive = user.IsActive,
            NationalCode = user.NationalCode,
            Roles = user.Roles.Select(x => RoleDto.FromRole(x.Role)).ToList()
        };
    }
}