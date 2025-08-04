namespace CoWork.Core.Domain.Identity.Dtos.Responses;
public record OtpResponse
{
    public DateTime ValidUntil { get; set; }
}
