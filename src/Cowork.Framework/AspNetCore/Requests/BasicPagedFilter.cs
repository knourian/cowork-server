namespace CoWork.Framework.AspNetCore.Requests;

public record BasicPagedFilter
{
    private int _pageNumber;

    /// <summary>
    /// Skip
    /// </summary>
    public int PageNumber
    {
        get => _pageNumber < 1 ? 1 : _pageNumber;
        set => _pageNumber = value;
    }

    private int _pageSize;

    /// <summary>
    /// Take
    /// </summary>
    public int PageSize
    {
        get => _pageSize == 0 ? 10 : _pageSize;
        set => _pageSize = value;
    }
}