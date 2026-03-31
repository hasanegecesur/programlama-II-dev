using System;
using System.Collections.Generic; // PriorityQueue burada yer alır [cite: 41, 73]

namespace Hafta2_HeapSoru2
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            int[] sayilar = { 45, 12, 89, 3, 56, 7, 22, 18, 90, 1, 34 };

            var minHeap = new PriorityQueue<int, int>();

            foreach (int sayi in sayilar)
            {
                minHeap.Enqueue(sayi, sayi);
            }

            Console.WriteLine("Dizideki En Küçük 5 Eleman:");

            for (int i = 1; i <= 5; i++)
            {
                if (minHeap.TryDequeue(out int kucukSayi, out int oncelik))
                {
                    Console.WriteLine($"{i}. en küçük sayı: {kucukSayi}");
                }
            }

            Console.WriteLine("\nKapatmak için bir tuşa basın");
            Console.ReadKey();
        }
    }
}