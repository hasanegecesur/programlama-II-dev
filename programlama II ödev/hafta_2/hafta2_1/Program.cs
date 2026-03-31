using System;
using System.Collections.Generic;

namespace Hafta2_Soru1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("n değerini girin: ");
            if (int.TryParse(Console.ReadLine(), out int n))
            {
                HesaplaVeYazdir(n);
            }

            Console.WriteLine("Kapatmak için bir tuşa basın");
            Console.ReadKey();
        }

        static void HesaplaVeYazdir(int n)
        {
            Stack<int> sayiYigini = new Stack<int>();

           
            for (int i = 1; i <= n; i++)
            {
                sayiYigini.Push(i);
            }

            int toplam = 0;

           
            while (sayiYigini.Count > 0)
            {
                toplam += sayiYigini.Pop();
            }

            Console.WriteLine($"{n} sayısına kadar olanların toplamı: {toplam}");
        }
    }
}