namespace CoWork.Core.Domain.Identity.Dtos.Requests;

public record ChangeUserActiveStatusRequest
{
    public bool IsActive { get; set; }
}