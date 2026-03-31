using System;

class Program
{
    static void Main()
    {
        int[] dizi = { 12, 45, 7, 23, 90, 5 };
        Console.WriteLine(EnBuyuk(dizi, dizi.Length));
        Console.ReadKey();
    }

    static int EnBuyuk(int[] dizi, int n)
    {
        if (n == 1) return dizi[0];
        return Math.Max(dizi[n - 1], EnBuyuk(dizi, n - 1));
    }
}