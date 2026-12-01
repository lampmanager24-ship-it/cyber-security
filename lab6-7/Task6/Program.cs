using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
    public static void Main()
    {
        string originalFileName = "test.txt";
        string encryptedFileName = "encrypted.dat";
        string keyFileName = "key.dat";

        // створюємо тестовий файл із початковим текстом
        string secretText = "Laboratorna robota po informasijnij bezpeci Mit21";
        File.WriteAllText(originalFileName, secretText, Encoding.UTF8);

        // зчитуємо байти з файлу
        byte[] plainData = File.ReadAllBytes(originalFileName);
        byte[] key = new byte[plainData.Length];
        byte[] encryptedData = new byte[plainData.Length];

        // генеруємо випадковий ключ такої ж довжини
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
        {
            rng.GetBytes(key);
        }

        // виконуємо операцію XOR (шифрування Вернама)
        for (int i = 0; i < plainData.Length; i++)
        {
            encryptedData[i] = (byte)(plainData[i] ^ key[i]);
        }

        // зберігаємо зашифровані дані та ключ у файли
        File.WriteAllBytes(encryptedFileName, encryptedData);
        File.WriteAllBytes(keyFileName, key);

        Console.WriteLine("Файл успішно зашифровано та збережено як encrypted.dat");
    }
}