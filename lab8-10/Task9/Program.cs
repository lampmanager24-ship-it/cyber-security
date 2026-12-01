using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
    public static void Main()
    {
        string originalText = "Laboratorna robota po informasijnij bezpeci Mit21";
        string userPassword = "mypassword123";
        int variant = 5; // твій номер варіанта
        int iterations = variant * 10000;

        Console.WriteLine("=== ШИФРУВАННЯ НА ОСНОВІ ПАРОЛЯ (PBKDF2) ===");

        // 1. генеруємо випадкову сіль (16 байт)
        byte[] salt = new byte[16];
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
        {
            rng.GetBytes(salt);
        }

        // 2. отримуємо ключ та вектор ініціалізації за допомогою Rfc2898DeriveBytes (PBKDF2)
        // Для AES-256 потрібен ключ 32 байти та IV 16 байт (разом 48 байт)
        byte[] derivedBytes;
        using (Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(userPassword, salt, iterations, HashAlgorithmName.SHA256))
        {
            derivedBytes = deriveBytes.GetBytes(48);
        }

        byte[] key = new byte[32];
        byte[] iv = new byte[16];
        Array.Copy(derivedBytes, 0, key, 0, 32);
        Array.Copy(derivedBytes, 32, iv, 0, 16);

        // 3. шифрування
        byte[] plainBytes = Encoding.UTF8.GetBytes(originalText);
        byte[] encrypted = Encrypt_Aes(plainBytes, key, iv);

        Console.WriteLine($"Кількість ітерацій PBKDF2: {iterations}");
        Console.WriteLine($"Зашифровано (Base64): {Convert.ToBase64String(encrypted)}");

        // 4. розшифрування
        byte[] decrypted = Decrypt_Aes(encrypted, key, iv);
        string resultText = Encoding.UTF8.GetString(decrypted);

        Console.WriteLine($"Відновлений текст: {resultText}");
    }

    public static byte[] Encrypt_Aes(byte[] data, byte[] key, byte[] iv)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;
            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    cs.Write(data, 0, data.Length);
                    cs.FlushFinalBlock();
                }
                return ms.ToArray();
            }
        }
    }

    public static byte[] Decrypt_Aes(byte[] data, byte[] key, byte[] iv)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;
            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Write))
                {
                    cs.Write(data, 0, data.Length);
                    cs.FlushFinalBlock();
                }
                return ms.ToArray();
            }
        }
    }
}