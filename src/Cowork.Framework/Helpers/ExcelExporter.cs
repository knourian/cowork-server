using System.Collections;

using ClosedXML.Excel;

namespace CoWork.Framework.Helpers;
public static class ExcelExporter
{
    public static void ExportComplexObjectToWorkbook<T>(IXLWorkbook workbook, T obj)
    {
        ArgumentNullException.ThrowIfNull(workbook);
        if (obj.IsNull())
        {
            return;
        }

        var type = typeof(T);
        var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        var listProps = props.Where(p => IsEnumerableOfSimpleObjects(p.PropertyType)).ToList();

        var flatSheet = workbook.Worksheets.Add("Main");

        ExportObjectToWorksheet(flatSheet, obj);

        // Export collections to their own sheets
        foreach (var prop in listProps)
        {
            var value = prop.GetValue(obj);
            if (value is not IEnumerable enumerable) continue;

            var elementType = prop.PropertyType.GetGenericArguments()[0];

            // Cast enumerable to correct type
            var castedList = typeof(Enumerable)
                .GetMethod(nameof(Enumerable.Cast))!
                .MakeGenericMethod(elementType)
                .Invoke(null, [enumerable]);

            var typedList = typeof(Enumerable)
                .GetMethod(nameof(Enumerable.ToList))!
                .MakeGenericMethod(elementType)
                .Invoke(null, [castedList]);

            if (typedList is not IEnumerable typedEnumerable || !typedEnumerable.Cast<object>().Any())
                continue;

            var sheet = workbook.Worksheets.Add(prop.Name);

            var method = typeof(ExcelExporter)
                .GetMethod(nameof(ExcelExporter.ExportListToWorksheet))!
                .MakeGenericMethod(elementType);

            method.Invoke(null, [sheet, typedEnumerable]);
        }
    }
    public static IXLWorksheet ExportObjectToWorksheet<T>(IXLWorksheet worksheet, T item)
    {
        ArgumentNullException.ThrowIfNull(worksheet);
        ArgumentNullException.ThrowIfNull(item);

        var props = GetSimpleReadableProperties(typeof(T));
        SetHeaderRow(worksheet, props);

        for (int col = 0; col < props.Count; col++)
        {
            var value = props[col].GetValue(item);
            worksheet.Cell(2, col + 1).Value = FormatValue(value);
        }

        return worksheet;
    }

    public static IXLWorksheet ExportListToWorksheet<T>(IXLWorksheet worksheet, IEnumerable<T> items)
    {
        ArgumentNullException.ThrowIfNull(worksheet);

        var itemList = items?.ToList() ?? throw new ArgumentNullException(nameof(items));

        var props = GetSimpleReadableProperties(typeof(T));

        SetHeaderRow(worksheet, props);

        for (int row = 0; row < itemList.Count; row++)
        {
            var item = itemList[row];
            for (int col = 0; col < props.Count; col++)
            {
                var value = props[col].GetValue(item);
                worksheet.Cell(row + 2, col + 1).Value = FormatValue(value);
            }
        }

        return worksheet;
    }

    private static void SetHeaderRow(IXLWorksheet worksheet, List<PropertyInfo> props)
    {
        for (int i = 0; i < props.Count; i++)
        {
            worksheet.Cell(1, i + 1).Value = props[i].Name;
            worksheet.Cell(1, i + 1).Style.Font.Bold = true;
        }
    }

    private static List<PropertyInfo> GetSimpleReadableProperties(Type type)
    {
        return type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                   .Where(p => p.CanRead && IsSimpleType(p.PropertyType))
                   .ToList();
    }

    private static bool IsSimpleType(Type type)
    {
        var underlyingType = Nullable.GetUnderlyingType(type) ?? type;
        return underlyingType.IsPrimitive
               || underlyingType.IsValueType
               || underlyingType == typeof(string)
               || underlyingType == typeof(DateTime)
               || underlyingType == typeof(Guid)
               || underlyingType.IsEnum;
    }

    private static string FormatValue(object value)
    {
        if (value.IsNull())
            return null;

        var type = value.GetType();
        var underlyingType = Nullable.GetUnderlyingType(type) ?? type;

        if (underlyingType.IsEnum)
            return ((Enum)value).GetDescription();

        if (underlyingType == typeof(decimal) || underlyingType == typeof(double) || underlyingType == typeof(float))
        {
            return string.Format("{0:0.####}", value);
        }

        return value.ToString();
    }

    private static bool IsEnumerableOfSimpleObjects(Type type)
    {
        if (!type.IsGenericType) return false;
        if (type.GetInterface(nameof(IEnumerable)) == null) return false;

        var genericType = type.GetGenericArguments()[0];
        return genericType.IsClass && genericType != typeof(string);
    }
}
