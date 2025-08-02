using System.Collections.ObjectModel;

namespace CoWork.Framework.Extensions;

public static class CollectionExtensions
{
    /// <summary>
    /// Check collection Has Childs ...
    /// </summary>
    /// <param name="source"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static bool HasChild<T>(this IList<T> source)
    {
        return !source.IsNull() && source.Any();
    }

    /// <summary>
    /// Check collection Has Childs ...
    /// </summary>
    /// <param name="source"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static bool HasChild<T>(this ICollection<T> source)
    {
        return !source.IsNull() && source.Count != 0;
    }

    /// <summary>
    /// Check collection Has Childs ...
    /// </summary>
    /// <param name="source"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static bool HasChild<T>(this IEnumerable<T> source)
    {
        return !source.IsNull() && source.Any();
    }

    /// <summary>
    /// Check specific type is Collection Type or not
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static bool IsCollectionType(this Type source)
    {
        if (source.IsNull() || !source.IsGenericType)
        {
            return false;
        }

        var genericTypeDefinition = source.GetGenericTypeDefinition();
        var result = genericTypeDefinition == typeof(List<>) ||
                     genericTypeDefinition == typeof(HashSet<>) ||
                     genericTypeDefinition == typeof(Collection<>) ||
                     genericTypeDefinition == typeof(ICollection<>) ||
                     genericTypeDefinition == typeof(IEnumerable<>);

        return result;
    }


    /// <summary>
    /// Adds the `AddRange` to an `IList`
    /// </summary>
    public static void AddRange<T>(this IList<T> source, IEnumerable<T> newList)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(newList);


        if (source is List<T> concreteList)
        {
            concreteList.AddRange(newList);
            return;
        }

        foreach (var element in newList)
        {
            source.Add(element);
        }
    }
}