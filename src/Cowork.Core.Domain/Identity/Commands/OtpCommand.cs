using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;
public record OtpCommand : ICommand<Response<OtpResponse>>
{
    public string Mobile { get; set; }
    public string Email { get; set; }
}
