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
        Console.Write(n + " ");
        Yazdir(n - 1);
    }
}