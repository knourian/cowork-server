namespace CoWork.Framework.Extensions;
public static class DecimalExtensions
{
    public static decimal ToUpperEven(this decimal value)
    {
        if (value % 2 == 0)
            return value;
        return Math.Ceiling(value / 2) * 2;
    }
}
