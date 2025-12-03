using System.Security.Cryptography;

namespace Course.Profile.Application.Helpers;

public sealed class PasswordHasher
{
    private const int Iterations = 100000;
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    public static string HashPassword(string password)
    {
        byte[] salt;
        byte[] hash;

        using (var derived = new Rfc2898DeriveBytes(password, SaltSize, Iterations, Algorithm))
        { 
            salt = derived.Salt;
            hash = derived.GetBytes(HashSize);
        }

        byte[] hashBytes = new byte[SaltSize + HashSize];
        Array.Copy(salt, 0, hashBytes, 0, SaltSize);
        Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);

        return Convert.ToBase64String(hashBytes);
    }

    public static bool VerifyPassword(string password, string hashedPassword)
    {
        byte[] hashBytes = Convert.FromBase64String(hashedPassword);

        byte[] salt = new byte[SaltSize];
        byte[] hash;
        Array.Copy(hashBytes, 0, salt, 0, SaltSize);

        using (var derived = new Rfc2898DeriveBytes(password, salt, Iterations, Algorithm))
        { 
            hash = derived.GetBytes(HashSize);
        }

        for (int i = 0; i < HashSize; i++)
        {
            if (hashBytes[i + SaltSize] != hash[i])
            {
                return false;
            }
        }

        return true;
    }
}