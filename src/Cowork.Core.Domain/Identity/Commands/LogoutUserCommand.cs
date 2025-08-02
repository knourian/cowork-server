using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;
public record LogoutUserCommand : ICommand<BoolResponse>
{
    public string RefreshToken { get; set; }
    public string UserId { get; set; }
}