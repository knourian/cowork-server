using CoWork.Framework.Localization;

namespace CoWork.Framework.AspNetCore.Responses;

public sealed class ErrorResponse<T> : Response<T>
{
    private ErrorResponse(ErrorCode errorCode, List<ErrorModel> errors, string message)
    {
        IsSuccess = false;
        ErrorCode = errorCode;
        Errors = errors;
        Message = message;
    }

    public ErrorCode ErrorCode { get; private set; }
    public List<ErrorModel> Errors { get; private set; }

    public static ErrorResponse<T> Create(ErrorCode errorCode, List<ErrorModel> errors = null,
        string message = MessageResources.ErrorMessage)
    {
        return new ErrorResponse<T>(errorCode, errors, message);
    }
}