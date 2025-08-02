using FluentValidation.Results;

namespace CoWork.Framework.Extensions;
public static class FluentValidationExtensions
{
    public static List<ErrorModel> ToErrorModel(this List<ValidationFailure> errors)
    {
        return errors.ConvertAll(x => new ErrorModel(x.ErrorMessage));
    }
}
