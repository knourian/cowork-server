namespace CoWork.Framework.Extensions;

public static class JsonExtensions
{
    private static readonly JsonSerializerOptions _jsonOption = new JsonSerializerOptions
    {
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <summary>
    /// Convert From Json String ...
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException">if value is null or empty string</exception>
    public static T FromJson<T>(this string value)
    {
        if (value.IsNullOrEmpty())
        {
            throw new ArgumentNullException(nameof(value), "value must not be null");
        }

        return JsonSerializer.Deserialize<T>(value, _jsonOption);
    }

    /// <summary>
    /// Convert object to Json ...
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public static string ToJson(this object obj)
    {
        if (obj.IsNull())
        {
            return string.Empty;
        }

        return JsonSerializer.Serialize(obj, _jsonOption);
    }
}