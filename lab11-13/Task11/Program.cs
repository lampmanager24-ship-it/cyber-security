using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
    private static string privateKeyPath = "private_container.xml";

    public static void Main()
    {
        string originalText = "Laboratorna robota po informasijnij bezpeci Mit21";
        Console.WriteLine("=== RSA: СХОВИЩЕ КЛЮЧІВ ===");

        SaveNewKey();

        byte[] encrypted = EncryptData(Encoding.UTF8.GetBytes(originalText));
        Console.WriteLine($"Зашифровано (Base64): {Convert.ToBase64String(encrypted)}");

        byte[] decrypted = DecryptData(encrypted);
        Console.WriteLine($"Відновлений текст: {Encoding.UTF8.GetString(decrypted)}");
    }

    public static void SaveNewKey()
    {
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            File.WriteAllText(privateKeyPath, rsa.ToXmlString(true));
        }
    }

    public static byte[] EncryptData(byte[] dataToEncrypt)
    {
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            rsa.FromXmlString(File.ReadAllText(privateKeyPath));
            return rsa.Encrypt(dataToEncrypt, true);
        }
    }

    public static byte[] DecryptData(byte[] dataToDecrypt)
    {
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            rsa.FromXmlString(File.ReadAllText(privateKeyPath));
            return rsa.Decrypt(dataToDecrypt, true);
        }
    }
}