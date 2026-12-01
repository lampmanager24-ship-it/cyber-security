using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
    public static void Main()
    {
        string keyPath = "Student_Key.xml";
        string messagePath = "greeting.dat";
        string greeting = "Vitannya vid studenta Mit21!";

        Console.WriteLine("=== RSA: ІНДИВІДУАЛЬНИЙ КЛЮЧ 2048-BIT ===");

        // генерація ключа 2048 біт та збереження у файл за прізвищем (транслітерацією)
        using (var rsa = new RSACryptoServiceProvider(2048))
        {
            rsa.PersistKeyInCsp = false;
            File.WriteAllText(keyPath, rsa.ToXmlString(false));
            Console.WriteLine($"Відкритий ключ 2048-bit збережено у файл: {keyPath}");

            // зашифрування привітання
            byte[] encryptedGreeting = rsa.Encrypt(Encoding.UTF8.GetBytes(greeting), true);
            File.WriteAllBytes(messagePath, encryptedGreeting);
            Console.WriteLine($"Зашифроване привітання записано у файл: {messagePath}");

            // розшифрування назад
            byte[] decryptedGreeting = rsa.Decrypt(File.ReadAllBytes(messagePath), true);
            Console.WriteLine($"Розшифроване привітання: {Encoding.UTF8.GetString(decryptedGreeting)}");
        }
    }
}