namespace CoWork.Core.Domain.Identity.Dtos.Requests;
public record OtpRequest
{
    public string Mobile { get; set; }
    public string Email { get; set; }
}
