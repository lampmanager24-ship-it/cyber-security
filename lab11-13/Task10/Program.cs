using System;
using System.Security.Cryptography;
using System.Text;

class Program
{
    private static RSAParameters _publicKey, _privateKey;

    public static void Main()
    {
        string originalText = "Laboratorna robota po informasijnij bezpeci Mit21";
        Console.WriteLine("=== RSA: КЛЮЧІ В ПАМ'ЯТІ ===");
        Console.WriteLine($"Початковий текст: {originalText}");

        // 1. генерація пари ключів у пам'яті
        AssignNewKey();

        // 2. зашифрування
        byte[] encryptedData = EncryptData(Encoding.UTF8.GetBytes(originalText));
        Console.WriteLine($"Зашифровано (Base64): {Convert.ToBase64String(encryptedData)}");

        // 3. розшифрування
        byte[] decryptedData = DecryptData(encryptedData);
        string decryptedText = Encoding.UTF8.GetString(decryptedData);
        Console.WriteLine($"Відновлений текст: {decryptedText}");
    }

    public static void AssignNewKey()
    {
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            _publicKey = rsa.ExportParameters(false);
            _privateKey = rsa.ExportParameters(true);
        }
    }

    public static byte[] EncryptData(byte[] dataToEncrypt)
    {
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            rsa.ImportParameters(_publicKey);
            return rsa.Encrypt(dataToEncrypt, true);
        }
    }

    public static byte[] DecryptData(byte[] dataToDecrypt)
    {
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            rsa.ImportParameters(_privateKey);
            return rsa.Decrypt(dataToDecrypt, true);
        }
    }
}