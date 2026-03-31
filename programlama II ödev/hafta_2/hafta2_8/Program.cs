using System;
using System.Collections.Generic;

namespace Hafta2_HeapSoru3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var skorTablosu = new PriorityQueue<string, int>();

            skorTablosu.Enqueue("Ahmet", -2500);
            skorTablosu.Enqueue("Mehmet", -1200);
            skorTablosu.Enqueue("Zeynep", -3800);
            skorTablosu.Enqueue("Can", -950);
            skorTablosu.Enqueue("Selin", -4200);

            Console.WriteLine("TOP 3 OYUNCU");

            for (int i = 1; i <= 3; i++)
            {
                if (skorTablosu.TryDequeue(out string oyuncu, out int negatifOncelik))
                {
                    int gercekSkor = -negatifOncelik;
                    Console.WriteLine($"{i}. Sırada: {oyuncu} | Skor: {gercekSkor}");
                }
            }

            Console.WriteLine("\nKapatmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}