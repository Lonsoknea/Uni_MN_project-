using System.Security.Cryptography;

namespace BackendProject.Helpers;

public static class TokenGenerator
{
    public static string GenerateSecureToken(int bytesLength = 64)
    {
        var bytes = RandomNumberGenerator.GetBytes(bytesLength);
        return Convert.ToHexString(bytes);
    }
}

