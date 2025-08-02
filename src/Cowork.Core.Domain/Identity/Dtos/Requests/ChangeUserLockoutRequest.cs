namespace CoWork.Core.Domain.Identity.Dtos.Requests;

public class ChangeUserLockoutRequest
{
    public bool Lockout { get; set; }
}