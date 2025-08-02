using System.ComponentModel;

namespace CoWork.Framework.Extensions;

public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        if (value == null)
            return string.Empty;

        var fieldInfo = value.GetType().GetField(value.ToString());

        if (fieldInfo == null)
        {
            return value.ToString();
        }

        var attribute = (DescriptionAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(DescriptionAttribute));

        return attribute?.Description ?? value.ToString();
    }

    public static List<KeyValuePair<string, int>> ToKeyValueList(this Type enumType)
    {
        if (!enumType.IsEnum)
            throw new ArgumentException("Type must be an enumeration", nameof(enumType));

        return Enum.GetValues(enumType)
                   .Cast<Enum>()
                   .Select(e => new KeyValuePair<string, int>(e.ToString(), Convert.ToInt32(e)))
                   .ToList();
    }

    public static Dictionary<int, string> ToValueDescriptionDictionary(this Type enumType)
    {
        if (!enumType.IsEnum)
            throw new ArgumentException("Type must be an enumeration", nameof(enumType));

        return Enum.GetValues(enumType)
                   .Cast<Enum>()
                   .ToDictionary(
                       e => Convert.ToInt32(e),
                       e => e.GetDescription() ?? e.ToString()
                   );
    }
}