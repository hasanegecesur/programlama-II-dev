using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(BasamakTopla(1234));
        Console.ReadKey();
    }

    static int BasamakTopla(int n)
    {
        if (n == 0) return 0;
        return (n % 10) + BasamakTopla(n / 10);
    }
}