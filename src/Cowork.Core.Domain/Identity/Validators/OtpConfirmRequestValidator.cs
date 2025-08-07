using CoWork.Core.Domain.Identity.Dtos.Requests;

using DNTPersianUtils.Core;

using FluentValidation;


namespace CoWork.Core.Domain.Identity.Validators;
public class OtpConfirmRequestValidator : AbstractValidator<OtpConfirmRequest>
{
    public OtpConfirmRequestValidator()
    {
        RuleFor(x => x.Mobile).Must(m => m.IsValidIranianMobileNumber()).When(x => !x.Mobile.IsNullOrEmpty());
        RuleFor(x => x.Email).EmailAddress().When(x => !x.Email.IsNullOrEmpty());
        RuleFor(x => x.OtpCode).NotEmpty();
    }
}
