namespace CoWork.Core.Domain.Identity.Dtos;
public record UserProfileDto
{
    public string UserId { get; set; }
    public object UserName { get; set; }
    public string LastName { get; set; }
    public string FirstName { get; set; }
    public string Email { get; set; }
}
