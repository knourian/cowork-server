using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Commands;

public record ChangeUserPasswordCommand : ICommand<Response<bool>>
{
    public ChangeUserPasswordCommand(string newPassword, string confirmPassword, long userId)
    {
        NewPassword = newPassword;
        ConfirmPassword = confirmPassword;
        UserId = userId;
    }

    public string NewPassword { get; set; }
    public string ConfirmPassword { get; set; }
    public long UserId { get; set; }
}