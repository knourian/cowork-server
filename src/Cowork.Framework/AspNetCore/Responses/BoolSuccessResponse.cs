using CoWork.Framework.Localization;

namespace CoWork.Framework.AspNetCore.Responses;

public sealed class BoolSuccessResponse : BoolResponse
{
    private BoolSuccessResponse(bool data, long count, string message)
    {
        IsSuccess = true;
        Data = data;
        Message = message;
        SetCount(count);
    }

    public bool Data { get; private set; }
    public long Count { get; private set; }

    public static BoolSuccessResponse Create(bool data = default, long count = 0,
        string message = MessageResources.SuccessMessage)
    {
        return new BoolSuccessResponse(data, count, message);
    }

    private void SetCount(long count)
    {
        if (count != 0)
        {
            Count = count;
            return;
        }

        if (Data.IsNull())
        {
            Count = 0;
            return;
        }
        Count = 1;
    }
}