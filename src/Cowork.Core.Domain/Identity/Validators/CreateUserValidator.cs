using FluentValidation;

using CoWork.Core.Domain.Identity.Dtos.Requests;

namespace CoWork.Core.Domain.Identity.Validators;
public class CreateUserValidator : AbstractValidator<CreateUserRequestDto>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.LastName).NotEmpty();
        RuleFor(x => x.UserName).NotEmpty();
        RuleFor(x => x.Password).NotEmpty();
        RuleFor(x => x.PasswordConfirmed).NotEmpty();
        RuleFor(x => x.PasswordConfirmed).Equal(x => x.Password).WithMessage("Password and confirm password Must be the same.");
        RuleFor(x => x.PhoneNumber).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}
