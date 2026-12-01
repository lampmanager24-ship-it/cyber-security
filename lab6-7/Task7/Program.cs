using System;
using System.IO;
using System.Text;

class Program
{
    public static void Main()
    {
        string encryptedFileName = "encrypted.dat";
        string keyFileName = "key.dat";
        string decryptedFileName = "decrypted.txt";

        // перевіряємо чи існують файли шифротексту та ключа
        if (!File.Exists(encryptedFileName) || !File.Exists(keyFileName))
        {
            Console.WriteLine("Помилка: файл шифротексту або ключа не знайдено! Спочатку запустіть програму шифрування.");
            return;
        }

        // зчитуємо зашифровані байти та ключ
        byte[] encryptedData = File.ReadAllBytes(encryptedFileName);
        byte[] key = File.ReadAllBytes(keyFileName);
        byte[] decryptedData = new byte[encryptedData.Length];

        // виконуємо зворотну операцію XOR для розшифрування
        for (int i = 0; i < encryptedData.Length; i++)
        {
            decryptedData[i] = (byte)(encryptedData[i] ^ key[i]);
        }

        // зберігаємо та виводимо розшифрований текст
        File.WriteAllBytes(decryptedFileName, decryptedData);
        string resultText = Encoding.UTF8.GetString(decryptedData);

        Console.WriteLine("Розшифрування успішне!");
        Console.WriteLine($"Відновлений текст: {resultText}");
    }
}