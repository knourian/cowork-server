using FluentValidation;

using CoWork.Core.Domain.Identity.Dtos.Requests;

namespace CoWork.Core.Domain.Identity.Validators;
public class EditUserValidator : AbstractValidator<EditUserRequestDto>
{
    public EditUserValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.LastName).NotEmpty();
        RuleFor(x => x.UserName).NotEmpty();
        RuleFor(x => x.PhoneNumber).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}
