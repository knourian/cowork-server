using System.Security.Claims;
using System.Security.Principal;
using System.Text;

using Microsoft.AspNetCore.Identity;

namespace CoWork.Framework.Extensions;

public static class IdentityExtensions
{
    public static string FindFirstValue(this ClaimsIdentity identity, string claimType)
    {
        return identity?.FindFirst(claimType)?.Value;
    }

    //
    // Summary:
    //     Finds the first claimType's value of the given IIdentity.
    public static string GetUserClaimValue(this IIdentity identity, string claimType)
    {
        return (identity as ClaimsIdentity)?.FindFirstValue(claimType);
    }

    //
    // Summary:
    //     Extracts the `ClaimTypes.GivenName`'s value of the given IIdentity.
    public static string GetUserFirstName(this IIdentity identity)
    {
        return identity?.GetUserClaimValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname");
    }

    //
    // Summary:
    //     Extracts the `ClaimTypes.NameIdentifier`'s value of the given IIdentity.
    public static T GetUserId<T>(this IIdentity identity) where T : IConvertible
    {
        string text =
            identity?.GetUserClaimValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
        if (text == null)
        {
            return default(T);
        }

        return (T)Convert.ChangeType(text, typeof(T), CultureInfo.InvariantCulture);
    }

    //
    // Summary:
    //     Extracts the `ClaimTypes.NameIdentifier`'s value of the given IIdentity.
    public static string GetUserId(this IIdentity identity)
    {
        return identity?.GetUserClaimValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
    }

    //
    // Summary:
    //     Extracts the `ClaimTypes.NameIdentifier`'s value of the given IIdentity.
    public static long? GetUserId(this ClaimsPrincipal user)
    {
        string text = user?.Identity?.GetUserId();
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        if (long.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var result))
        {
            return result;
        }

        return null;
    }

    //
    // Summary:
    //     Extracts the `ClaimTypes.Surname`'s value of the given IIdentity.
    public static string GetUserLastName(this IIdentity identity)
    {
        return identity?.GetUserClaimValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname");
    }

    //
    // Summary:
    //     Extracts the `ClaimTypes.GivenName` + `ClaimTypes.Surname`'s value of the given
    //     IIdentity.
    public static string GetUserFullName(this IIdentity identity)
    {
        return identity.GetUserFirstName() + " " + identity.GetUserLastName();
    }

    //
    // Summary:
    //     Return the GetUserFullName, otherwise the `ClaimTypes.Name`'s value.
    public static string GetUserDisplayName(this IIdentity identity)
    {
        string userFullName = identity.GetUserFullName();
        if (!string.IsNullOrWhiteSpace(userFullName))
        {
            return userFullName;
        }

        return identity.GetUserName();
    }

    //
    // Summary:
    //     Extracts the `ClaimTypes.Name`'s value of the given IIdentity.
    public static string GetUserName(this IIdentity identity)
    {
        return identity?.GetUserClaimValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name");
    }

    public static string DumpErrors(this IdentityResult result, bool useHtmlNewLine = false)
    {
        if (result == null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        var results = new StringBuilder();
        if (!result.Succeeded)
        {
            foreach (var errorDescription in result.Errors.Select(x => x.Description).Distinct())
            {
                if (string.IsNullOrWhiteSpace(errorDescription))
                {
                    continue;
                }

                if (!useHtmlNewLine)
                {
                    results.AppendLine(errorDescription);
                }
                else
                {
                    results.Append(errorDescription).AppendLine("<br/>");
                }
            }
        }

        return results.ToString();
    }
}