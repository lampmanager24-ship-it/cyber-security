using System;
using System.Security.Cryptography;
using System.Text;

class SaltedHash
{
    public static void Main()
    {
        string password = "mysecretpassword";
        byte[] salt = GenerateSalt();
        byte[] hash = ComputeSaltedHash(password, salt);
        
        Console.WriteLine($"Пароль: {password}");
        Console.WriteLine($"Сіль (Base64): {Convert.ToBase64String(salt)}");
        Console.WriteLine($"Хеш (Base64): {Convert.ToBase64String(hash)}");
    }

    public static byte[] GenerateSalt()
    {
        byte[] salt = new byte[16];
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
        {
            rng.GetBytes(salt);
        }
        return salt;
    }

    public static byte[] ComputeSaltedHash(string password, byte[] salt)
    {
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
        byte[] plainTextWithSalt = new byte[passwordBytes.Length + salt.Length];
        
        Buffer.BlockCopy(passwordBytes, 0, plainTextWithSalt, 0, passwordBytes.Length);
        Buffer.BlockCopy(salt, 0, plainTextWithSalt, passwordBytes.Length, salt.Length);
        
        using (SHA256 sha256 = SHA256.Create())
        {
            return sha256.ComputeHash(plainTextWithSalt);
        }
    }
}