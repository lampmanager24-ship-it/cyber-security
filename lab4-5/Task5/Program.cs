using System;
using System.Collections.Generic;
using System.Security.Cryptography;

class Program
{
    class UserRecord
    {
        public string Username { get; set; }
        public byte[] Hash { get; set; }
        public byte[] Salt { get; set; }
    }

    private static Dictionary<string, UserRecord> database = new Dictionary<string, UserRecord>();
    private static int iterations = 50000; // заміни на твій розрахунок: варіант * 10000

    public static void Main()
    {
        // тест реєстрації
        RegisterUser("ivan", "securepassword123");
        
        // тест успішної автентифікації
        bool success = AuthenticateUser("ivan", "securepassword123");
        Console.WriteLine($"Автентифікація успішна: {success}");
        
        // тест хибної автентифікації
        bool failed = AuthenticateUser("ivan", "wrongpassword");
        Console.WriteLine($"Автентифікація успішна (хибна): {failed}");
    }

    public static void RegisterUser(string username, string password)
    {
        byte[] salt = new byte[16];
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
        {
            rng.GetBytes(salt);
        }
        byte[] hash = ComputeHash(password, salt, iterations);
        database[username] = new UserRecord { Username = username, Salt = salt, Hash = hash };
    }

    public static bool AuthenticateUser(string username, string password)
    {
        if (database.TryGetValue(username, out UserRecord userRecord))
        {
            byte[] computedHash = ComputeHash(password, userRecord.Salt, iterations);
            return SlowEquals(computedHash, userRecord.Hash);
        }
        return false;
    }

    private static byte[] ComputeHash(string password, byte[] salt, int iterations)
    {
        using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
        {
            return pbkdf2.GetBytes(32);
        }
    }

    private static bool SlowEquals(byte[] a, byte[] b)
    {
        uint diff = (uint)a.Length ^ (uint)b.Length;
        for (int i = 0; i < a.Length && i < b.Length; i++)
        {
            diff |= (uint)(a[i] ^ b[i]);
        }
        return diff == 0;
    }
}