namespace CoWork.Core.Domain.Identity.Dtos.Requests;
public class OtpConfirmRequest
{
    public string OtpCode { get; set; }
    public string Mobile { get; set; }
}
