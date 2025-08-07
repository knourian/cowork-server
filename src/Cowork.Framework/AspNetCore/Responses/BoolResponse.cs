using CoWork.Framework.Localization;

namespace CoWork.Framework.AspNetCore.Responses;
public class BoolResponse : Response<bool>
{
    public static new BoolResponse Success(bool data = true, long count = 0, string message = MessageResources.SuccessMessage)
    {
        return BoolSuccessResponse.Create(data, count, message);
    }

    public static new BoolResponse Error(ErrorCode errorCode, List<ErrorModel> errors = null, string message = MessageResources.ErrorMessage)
    {
        return BoolErrorResponse.Create(errorCode, errors, message);
    }
}
