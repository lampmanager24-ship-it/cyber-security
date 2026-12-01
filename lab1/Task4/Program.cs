using System;
using System.Security.Cryptography;

class Program
{
    static void Main()
    {
        for (int attempt = 1; attempt <= 3; attempt++)
        {
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                byte[] randomBytes = new byte[16];
                rng.GetBytes(randomBytes);
                
                string base64Result = Convert.ToBase64String(randomBytes);
                Console.WriteLine($"Спроба {attempt}: {base64Result}");
            }
        }
    }
}