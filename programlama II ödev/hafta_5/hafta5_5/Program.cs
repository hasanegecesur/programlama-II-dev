using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(Toplam(5));
        Console.ReadKey();
    }

    static int Toplam(int n)
    {
        if (n <= 1) return n;
        return n + Toplam(n - 1);
    }
}