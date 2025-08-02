using System.Text;

namespace CoWork.Framework.Helpers;

public static class CryptographicHelper
{
    private static readonly RandomNumberGenerator Rand = RandomNumberGenerator.Create();

    public static string GetSHA256Hash(string input)
    {
        var byteValue = Encoding.UTF8.GetBytes(input);
        var byteHash = SHA256.HashData(byteValue);
        return Convert.ToBase64String(byteHash);
    }

    public static Guid CreateCryptographicallySecureGuid()
    {
        var bytes = new byte[16];
        Rand.GetBytes(bytes);
        return new Guid(bytes);
    }
}