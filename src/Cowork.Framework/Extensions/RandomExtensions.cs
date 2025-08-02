namespace CoWork.Framework.Extensions;

public static class RandomExtensions
{
    /// <summary>
    /// Append random N-Digit to the string
    /// </summary>
    /// <param name="prefix"></param>
    /// <param name="count"></param>
    /// <returns></returns>
    public static string AppendRandomCode(this string prefix, int count = 5)
    {
        var rnd = RandomNumberGenerator.GetInt32((int)Math.Pow(10, count - 1),
            (int)Math.Pow(10, count));

        return $"{prefix}{rnd.ToString(CultureInfo.InvariantCulture)}";
    }
}