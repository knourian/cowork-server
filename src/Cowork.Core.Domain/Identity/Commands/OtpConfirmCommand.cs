using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;
public record OtpConfirmCommand : ICommand<BoolResponse>
{
    public string Mobile { get; set; }
    public string Email { get; set; }
    public string OtpCode { get; set; }
}
