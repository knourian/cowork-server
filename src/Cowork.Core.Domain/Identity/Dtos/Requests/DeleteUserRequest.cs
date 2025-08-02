namespace CoWork.Core.Domain.Identity.Dtos.Requests;
public record DeleteUserRequest
{
    public long UserId { get; set; }
}
