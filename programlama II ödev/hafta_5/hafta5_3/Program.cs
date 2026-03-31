using System;

class Program
{
    static void Main()
    {
        int[] sayilar = { 10, 20, 30, 40 };
        DiziYaz(sayilar, 0);
        Console.ReadKey();
    }

    static void DiziYaz(int[] dizi, int index)
    {
        if (index == dizi.Length) return;
        Console.WriteLine(dizi[index]);
        DiziYaz(dizi, index + 1);
    }
}