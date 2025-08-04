namespace CoWork.Core.Domain.Identity.Dtos.Requests;

public record ChangeUserLockoutRequest
{
    public bool Lockout { get; set; }
}