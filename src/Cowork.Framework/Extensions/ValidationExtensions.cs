using Microsoft.AspNetCore.Identity;

namespace CoWork.Framework.Extensions;

public static class ValidationExtensions
{
    public static List<ErrorModel> ToErrorModelList(this IEnumerable<IdentityError> errors)
    {
        return errors.Select(x => new ErrorModel { ErrorMessage = $"{x.Code}-{x.Description}" }).ToList();
    }
}