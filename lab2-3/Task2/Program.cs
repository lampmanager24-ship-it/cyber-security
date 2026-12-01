using System;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static void Main()
    {
        string message = "Важливий документ лабораторної роботи";
        byte[] messageBytes = Encoding.UTF8.GetBytes(message);

        // Генеруємо секретний ключ за допомогою криптостійкого генератора
        byte[] secretKey = new byte[32]; // 256-бітний ключ
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(secretKey);
        }

        Console.WriteLine($"Повідомлення: {message}");
        Console.WriteLine($"Секретний ключ (Base64): {Convert.ToBase64String(secretKey)}\n");

        // 1. Обчислення HMACSHA256 для відправника
        byte[] hmacSignature;
        using (HMACSHA256 hmac = new HMACSHA256(secretKey))
        {
            hmacSignature = hmac.ComputeHash(messageBytes);
        }
        Console.WriteLine($"Згенерований HMAC (Base64): {Convert.ToBase64String(hmacSignature)}");

        // 2. Перевірка автентичності (успішна для незміненого повідомлення)
        bool isValidOriginal = VerifyHmac(messageBytes, secretKey, hmacSignature);
        Console.WriteLine($"Перевірка цілісності оригінального повідомлення: {isValidOriginal}");

        // 3. Перевірка з підробленим повідомленням (зловмисник змінив текст)
        string tamperedMessage = "Важливий документ лабораторної роботи [ЗМІНЕНО]";
        byte[] tamperedBytes = Encoding.UTF8.GetBytes(tamperedMessage);
        
        bool isValidTampered = VerifyHmac(tamperedBytes, secretKey, hmacSignature);
        Console.WriteLine($"Перевірка цілісності підробленого повідомлення: {isValidTampered}");
    }

    static bool VerifyHmac(byte[] message, byte[] key, byte[] incomingHmac)
    {
        using (HMACSHA256 hmac = new HMACSHA256(key))
        {
            byte[] computedHmac = hmac.ComputeHash(message);
            // Використовуємо захищене порівняння за часом, щоб уникнути атак за часом (timing attacks)
            return CryptographicOperations.FixedTimeEquals(computedHmac, incomingHmac);
        }
    }
}
