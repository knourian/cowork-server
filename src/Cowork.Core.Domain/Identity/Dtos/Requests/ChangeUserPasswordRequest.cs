namespace CoWork.Core.Domain.Identity.Dtos.Requests;

public record ChangeUserPasswordRequest
{
    public required string ConfirmPassword { get; set; }
    public required string NewPassword { get; set; }
}