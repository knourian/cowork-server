using System.Text.RegularExpressions;

namespace CoWork.Framework.Extensions;

public static class StringExtensions
{
    /// <summary>
    /// This method is for facilitating the usage of string.Format() method. Instead of the pattern "Action=>Object" it uses the pattern "Object=>Action". It replaces all formatting placeholders with provided arguments. Use it like "Error happened in processing order number {0}".Fill(Order.Id)
    /// </summary>
    /// <param name="text">The formatting text</param>
    /// <param name="args">Related arguments for placeholders</param>
    /// <returns>A formatted text</returns>
    public static string Format(this string text, params object[] args)
    {
        return string.Format(text, args);
    }

    /// <summary>
    /// Determines whether the specified string is a valid email address.
    /// </summary>
    /// <remarks>This method checks if the input string conforms to a basic email address format.  It returns
    /// <see langword="false"/> if the input is <see langword="null"/>, empty, or consists only of whitespace.</remarks>
    /// <param name="email">The string to validate as an email address.</param>
    /// <returns><see langword="true"/> if the specified string is a valid email address; otherwise, <see langword="false"/>.</returns>
    public static bool IsEmail(this string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }
        // Use RegexOptions.Compiled and Regex timeout to mitigate ReDoS risk
        var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        var regex = new Regex(emailPattern, RegexOptions.Compiled, TimeSpan.FromMilliseconds(250));
        return regex.IsMatch(email);
    }
}