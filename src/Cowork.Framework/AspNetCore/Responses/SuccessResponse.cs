using CoWork.Framework.Localization;

namespace CoWork.Framework.AspNetCore.Responses;

public sealed class SuccessResponse<T> : Response<T>
{
    private SuccessResponse(T data, long count, string message)
    {
        IsSuccess = true;
        Data = data;
        Message = message;
        SetCount(count);
    }

    public T Data { get; private set; }
    public long Count { get; private set; }

    public static SuccessResponse<T> Create(T data = default, long count = 0,
        string message = MessageResources.SuccessMessage)
    {
        return new SuccessResponse<T>(data, count, message);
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

        if (Data.GetType().IsCollectionType())
        {
            if (!Data.IsNull())
            {
                Count = ((IEnumerable<object>)Data).Count();
            }
        }
        else
        {
            Count = 1;
        }
    }
}