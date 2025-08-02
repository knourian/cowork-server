namespace CoWork.Core.Domain.Identity.Dtos.Requests;
public record EditUserRequestDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public bool IsActive { get; set; }

    public long[] RoleIds { get; set; }
}
