namespace CoWork.Core.Domain.Identity.Dtos.Requests;

public record ChangePasswordRequest
{
    public required string OldPassword { get; set; }
    public required string ConfirmPassword { get; set; }
    public required string NewPassword { get; set; }
}