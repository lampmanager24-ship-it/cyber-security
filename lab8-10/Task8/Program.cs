using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
    public static void Main()
    {
        string originalText = "Laboratorna robota po informasijnij bezpeci Mit21";
        byte[] dataToEncrypt = Encoding.UTF8.GetBytes(originalText);

        Console.WriteLine("=== ТЕСТУВАННЯ АЛГОРИТМУ AES ===");
        Console.WriteLine($"Початковий текст: {originalText}");

        // генерація випадкового ключа та вектора ініціалізації для AES
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.GenerateKey();
            aesAlg.GenerateIV();

            // шифрування
            byte[] encryptedData = EncryptStringToBytes_Aes(dataToEncrypt, aesAlg.Key, aesAlg.IV);
            Console.WriteLine($"Зашифровано (Base64): {Convert.ToBase64String(encryptedData)}");

            // розшифрування
            byte[] decryptedData = DecryptStringFromBytes_Aes(encryptedData, aesAlg.Key, aesAlg.IV);
            string decryptedText = Encoding.UTF8.GetString(decryptedData);
            Console.WriteLine($"Відновлений текст: {decryptedText}");
        }
    }

    public static byte[] EncryptStringToBytes_Aes(byte[] plainText, byte[] Key, byte[] IV)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = Key;
            aesAlg.IV = IV;

            ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

            using (MemoryStream msEncrypt = new MemoryStream())
            {
                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                {
                    csEncrypt.Write(plainText, 0, plainText.Length);
                    csEncrypt.FlushFinalBlock();
                }
                return msEncrypt.ToArray();
            }
        }
    }

    public static byte[] DecryptStringFromBytes_Aes(byte[] cipherText, byte[] Key, byte[] IV)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = Key;
            aesAlg.IV = IV;

            ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

            using (MemoryStream msDecrypt = new MemoryStream())
            {
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Write))
                {
                    csDecrypt.Write(cipherText, 0, cipherText.Length);
                    csDecrypt.FlushFinalBlock();
                }
                return msDecrypt.ToArray();
            }
        }
    }
}