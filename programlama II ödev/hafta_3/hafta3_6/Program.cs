using System;
using System.Collections.Generic;

namespace Hafta3_List_Soru3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> sayilar = new List<int> { 4, 8, 15, 16, 23, 42 };
            int[] dizi = new int[15];

            sayilar.CopyTo(dizi, 5);

            for (int i = 0; i < 15; i++)
            {
                Console.WriteLine("İndeks " + i + ": " + dizi[i]);
            }

            sayilar.Clear();
            Console.WriteLine("Liste temizlendi. Count: " + sayilar.Count);

            Console.ReadKey();
        }
    }
}