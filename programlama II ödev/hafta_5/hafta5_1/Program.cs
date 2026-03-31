using System;

class Program
{
    static void Main()
    {
        Yazdir(5);
        Console.ReadKey();
    }

    static void Yazdir(int n)
    {
        if (n == 0) return;
        Yazdir(n - 1);
        Console.Write(n + " ");
    }
}