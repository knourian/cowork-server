using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;

public record CreateUserCommand : ITransactionalCommand<Response<bool>>
{
    public CreateUserCommand(string firstName, string lastName, string userName, string email, string password, string phoneNumber, long[] roleIds, bool isActive)
    {
        FirstName = firstName;
        LastName = lastName;
        UserName = userName;
        Email = email;
        Password = password;
        PhoneNumber = phoneNumber;
        RoleIds = roleIds;
        IsActive = isActive;
    }

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Password { get; set; }
    public string PasswordConfirmed { get; set; }
    public bool IsActive { get; set; }
    public long[] RoleIds { get; set; }
}
