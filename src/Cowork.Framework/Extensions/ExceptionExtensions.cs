namespace CoWork.Framework.Extensions;

public static class ExceptionExtensions
{
    public static List<ErrorModel> ToErrorModelList(this Exception exception)
    {
        var errors = new List<ErrorModel>
        {
            new ErrorModel { ErrorMessage = exception.Message }
        };

        if (exception.InnerException != null)
        {
            errors.Add(new ErrorModel { ErrorMessage = exception.InnerException.Message });
        }

        return errors;
    }
}