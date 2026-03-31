using System;
using System.Collections.Generic;

namespace Hafta3_List_Soru1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> notlar = new List<int>();

            for (int i = 1; i <= 5; i++)
            {
                Console.Write(i + ". notu girin: ");
                notlar.Add(int.Parse(Console.ReadLine()));
            }

            Console.WriteLine("Not sayısı: " + notlar.Count);

            notlar.Sort();
            foreach (var not in notlar)
            {
                Console.WriteLine(not);
            }

            notlar.Reverse();
            foreach (var not in notlar)
            {
                Console.WriteLine(not);
            }

            Console.WriteLine("0. indeksteki eleman: " + notlar[0]);

            Console.ReadKey();
        }
    }
}