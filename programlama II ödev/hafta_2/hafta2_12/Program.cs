using System;
using System.Collections.Generic;

namespace Hafta2_HeapSoru7
{
    internal class Program
    {
        static PriorityQueue<int, int> solMaxHeap = new PriorityQueue<int, int>();
        static PriorityQueue<int, int> sagMinHeap = new PriorityQueue<int, int>();

        static void Main(string[] args)
        {
            int[] akis = { 5, 15, 1, 3, 2, 8, 7, 9, 10, 6, 11, 4 };

            Console.WriteLine("Sayı Akışı ve Median Hesaplama");

            foreach (int sayi in akis)
            {
                SayiEkle(sayi);
                Console.WriteLine($"Eklenen: {sayi,-2} | Güncel Median: {MedianBul()}");
            }

            Console.WriteLine("\nKapatmak için bir tuşa basın...");
            Console.ReadKey();
        }

        static void SayiEkle(int num)
        {
            solMaxHeap.Enqueue(num, -num);

            int enBuyukSol = solMaxHeap.Dequeue();
            sagMinHeap.Enqueue(enBuyukSol, enBuyukSol);

            if (sagMinHeap.Count > solMaxHeap.Count)
            {
                int enKucukSag = sagMinHeap.Dequeue();
                solMaxHeap.Enqueue(enKucukSag, -enKucukSag);
            }
        }

        static double MedianBul()
        {
            if (solMaxHeap.Count > sagMinHeap.Count)
            {
                return solMaxHeap.Peek();
            }
            return (solMaxHeap.Peek() + sagMinHeap.Peek()) / 2.0;
        }
    }
}