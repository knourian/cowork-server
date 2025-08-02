using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;
public record EditUserCommand : ICommand<Response<bool>>
{
    public EditUserCommand(long id, string firstName, string lastName, string userName, string email, string phoneNumber, long[] roleIds, bool isActive)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        UserName = userName;
        Email = email;
        PhoneNumber = phoneNumber;
        RoleIds = roleIds;
        IsActive = isActive;
    }

    public long Id { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public string UserName { get; }
    public string Email { get; }
    public string PhoneNumber { get; }
    public long[] RoleIds { get; }
    public bool IsActive { get; }
}