namespace CoWork.Framework.AspNetCore.Responses;

public abstract class BaseResponse
{
    public bool IsSuccess { get; protected set; }
    public string Message { get; protected set; }

    public void SetMessage(string value)
    {
        Message = value;
    }
}