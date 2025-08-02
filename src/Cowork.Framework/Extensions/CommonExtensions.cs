namespace CoWork.Framework.Extensions;

public static class CommonExtensions
{
    /// <summary>
    /// Check object is Null ...
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNull(this object source)
    {
        return source == null;
    }

    /// <summary>
    /// Check a string is Null or Empty ...
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullOrEmpty(this string source)
    {
        return string.IsNullOrEmpty(source);
    }
    /// <summary>
    /// Check a string is Null or WhiteSpace ...
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsNullOrWhiteSpace(this string source)
    {
        return string.IsNullOrWhiteSpace(source);
    }

}