using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
    public static void Main()
    {
        string publicKeyPath = "public_key.xml";
        string cipherPath = "encrypted_rsa.dat";
        string originalText = "Laboratorna robota po informasijnij bezpeci Mit21";

        Console.WriteLine("=== RSA: РОБОТА З ФАЙЛАМИ КЛЮЧІВ ===");

        // 1. генерація та збереження відкритого ключа у файл
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            File.WriteAllText(publicKeyPath, rsa.ToXmlString(false));
            
            // 2. зашифрування власним відкритим ключем
            byte[] encrypted = rsa.Encrypt(Encoding.UTF8.GetBytes(originalText), true);
            File.WriteAllBytes(cipherPath, encrypted);
            Console.WriteLine("Файл успішно зашифровано з використанням XML-ключа!");

            // 3. розшифрування закритим ключем
            byte[] decrypted = rsa.Decrypt(File.ReadAllBytes(cipherPath), true);
            Console.WriteLine($"Відновлений текст: {Encoding.UTF8.GetString(decrypted)}");
        }
    }
}