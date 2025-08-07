using CoWork.Core.Domain.Identity.Dtos.Requests;

using DNTPersianUtils.Core;

using FluentValidation;

namespace CoWork.Core.Domain.Identity.Validators;
public class OtpRequestValidator : AbstractValidator<OtpRequest>
{
    public OtpRequestValidator()
    {
        RuleFor(x => x.Mobile).Must(m => m.IsValidIranianMobileNumber()).When(x => !x.Mobile.IsNullOrEmpty());
        RuleFor(x => x.Email).EmailAddress().When(x => !x.Email.IsNullOrEmpty());
    }
}
