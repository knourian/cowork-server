namespace CoWork.Framework.AspNetCore.Requests;

public record DateFilter : BasicPagedFilter
{
    private DateTime? _fromDate;

    /// <summary>
    /// FromDate
    /// </summary>
    public DateTime FromDate
    {
        get => _fromDate?.Date ?? DateTime.UtcNow.Date;
        set => _fromDate = value;
    }

    private DateTime? _toDate;

    /// <summary>
    /// ToDate
    /// </summary>
    public DateTime ToDate
    {
        get => _toDate?.Date ?? FromDate.AddDays(1).AddSeconds(-1);
        set => _toDate = value;
    }
}