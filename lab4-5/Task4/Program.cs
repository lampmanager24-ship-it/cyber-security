using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

class Program
{
    public static void Main()
    {
        string password = "testpassword";
        int variant = 5; // упиши свій номер варіанта
        int startIterations = variant * 10000;
        int step = 50000;
        
        for (int i = 0; i < 10; i++)
        {
            int iterations = startIterations + (i * step);
            Stopwatch sw = Stopwatch.StartNew();
            ComputePbkdf2(password, iterations);
            sw.Stop();
            
            Console.WriteLine($"Ітерацій: {iterations} | Час (мс): {sw.ElapsedMilliseconds}");
        }
    }

    public static byte[] ComputePbkdf2(string password, int iterations)
    {
        using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, 16, iterations, HashAlgorithmName.SHA256))
        {
            return pbkdf2.GetBytes(32);
        }
    }
}