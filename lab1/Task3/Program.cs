using System;

class Program
{
    static void Main()
    {
        Random rand1 = new Random(1234);
        Random rand2 = new Random(1234);
        
        Console.WriteLine("Послідовність 1 (seed: 1234):");
        for (int i = 0; i < 5; i++)
        {
            Console.Write(rand1.Next(1, 101) + " ");
        }
        Console.WriteLine();

        Console.WriteLine("Послідовність 2 (seed: 1234):");
        for (int i = 0; i < 5; i++)
        {
            Console.Write(rand2.Next(1, 101) + " ");
        }
        Console.WriteLine();

        Random rand3 = new Random(5678);
        Console.WriteLine("Послідовність 3 (seed: 5678):");
        for (int i = 0; i < 5; i++)
        {
            Console.Write(rand3.Next(1, 101) + " ");
        }
        Console.WriteLine();
    }
}