namespace CoWork.Core.Domain.Identity.Dtos.Requests;
public record OtpConfirmRequest
{
    public string OtpCode { get; set; }
    public string Mobile { get; set; }
    public string Email { get; set; }
}
