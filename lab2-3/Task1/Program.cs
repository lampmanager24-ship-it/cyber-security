using System;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static void Main()
    {
        // Дані для перевірки (однакові та трохи відмінна зміна для демонстрації лавинного ефекту)
        string data1 = "Hello World!";
        string data2 = "Hello World!";
        string data3 = "Hello World?"; // змінено лише один символ

        byte[] bytes1 = Encoding.UTF8.GetBytes(data1);
        byte[] bytes2 = Encoding.UTF8.GetBytes(data2);
        byte[] bytes3 = Encoding.UTF8.GetBytes(data3);

        Console.WriteLine("=== ПОРІВНЯННЯ АЛГОРИТМІВ ТА РОЗМІРІВ ХЕШІВ ===");
        ComputeAndPrintAll("Дані 1: " + data1, bytes1);
        
        Console.WriteLine("\n=== ПЕРЕВІРКА ІДЕНТИЧНОСТІ ДЛЯ ОДНАКОВИХ ДАНИХ ===");
        ComputeAndPrintAll("Дані 2: " + data2, bytes2);

        Console.WriteLine("\n=== ДЕМОНСТРАЦІЯ ЛАВИННОГО ЕФЕКТУ (ЗМІНА ОДНОГО СИМВОЛУ) ===");
        ComputeAndPrintAll("Дані 3: " + data3, bytes3);
    }

    static void ComputeAndPrintAll(string label, byte[] data)
    {
        Console.WriteLine(label);

        // MD5 (16 байт)
        using (MD5 md5 = MD5.Create())
        {
            byte[] hash = md5.ComputeHash(data);
            Console.WriteLine($"  MD5    ({hash.Length} байт): {Convert.ToBase64String(hash)}");
        }

        // SHA1 (20 байт)
        using (SHA1 sha1 = SHA1.Create())
        {
            byte[] hash = sha1.ComputeHash(data);
            Console.WriteLine($"  SHA1   ({hash.Length} байт): {Convert.ToBase64String(hash)}");
        }

        // SHA256 (32 байти)
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hash = sha256.ComputeHash(data);
            Console.WriteLine($"  SHA256 ({hash.Length} байт): {Convert.ToBase64String(hash)}");
        }

        // SHA384 (48 байт)
        using (SHA384 sha384 = SHA384.Create())
        {
            byte[] hash = sha384.ComputeHash(data);
            Console.WriteLine($"  SHA384 ({hash.Length} байт): {Convert.ToBase64String(hash)}");
        }

        // SHA512 (64 байти)
        using (SHA512 sha512 = SHA512.Create())
        {
            byte[] hash = sha512.ComputeHash(data);
            Console.WriteLine($"  SHA512 ({hash.Length} байт): {Convert.ToBase64String(hash)}");
        }
        Console.WriteLine(new string('-', 50));
    }
}