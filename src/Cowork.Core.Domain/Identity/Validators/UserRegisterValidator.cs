using CoWork.Core.Domain.Identity.Dtos.Requests;

using DNTPersianUtils.Core;

using FluentValidation;

namespace CoWork.Core.Domain.Identity.Validators;
public class UserRegisterValidator : AbstractValidator<RegisterRequest>
{
    public UserRegisterValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.LastName).NotEmpty();
        RuleFor(x => x.Mobile).NotEmpty().Must(m => m.IsValidIranianMobileNumber());
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
        RuleFor(x => x.NationalCode).NotEmpty().Must(c => c.IsValidIranianNationalCode());
        RuleFor(x => x.DateOfBirth).NotEmpty();
        RuleFor(x => x.File).NotEmpty();
    }
}
