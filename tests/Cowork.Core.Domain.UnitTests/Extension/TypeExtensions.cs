namespace CoWork.Core.Domain.Tests.Extension;
public static class TypeExtensions
{
    public static bool IsRecord(this Type type)
    {
        return type.GetMethod("<Clone>$") != null;
    }
}