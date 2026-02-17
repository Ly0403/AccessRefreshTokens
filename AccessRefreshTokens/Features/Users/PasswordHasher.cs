using System.Security.Cryptography;
using System.Text;

namespace AccessRefreshTokens.Features.Users;

public static class PasswordHasher
{
    public static string HashValue(string password)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));

        return Convert.ToHexString(hash);
    }
}
