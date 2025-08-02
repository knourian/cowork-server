using CoWork.Framework.Localization;

namespace CoWork.Framework.AspNetCore.Responses;

public class Response<T> : BaseResponse
{
    public static Response<T> Success(T data = default, long count = 0,
        string message = MessageResources.SuccessMessage)
    {
        return SuccessResponse<T>.Create(data, count, message);
    }

    public static Response<T> Error(ErrorCode errorCode, List<ErrorModel> errors = null,
        string message = MessageResources.ErrorMessage)
    {
        return ErrorResponse<T>.Create(errorCode, errors, message);
    }
}