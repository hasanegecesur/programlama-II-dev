using System;
using System.Collections.Generic;

namespace Hafta2_HeapSoru5
{
    internal class Program
    {
        static long eklenmeSayaci = 0;

        static void Main(string[] args)
        {
            var stabilKuyruk = new PriorityQueue<string, (int Priority, long Order)>();

            Ekle(stabilKuyruk, "Dosya İndir", 1);
            Ekle(stabilKuyruk, "Veriyi İşle", 1);
            Ekle(stabilKuyruk, "Sonucu Kaydet", 1);

            Ekle(stabilKuyruk, "Sistemi Kapat", 0);

            Console.WriteLine("STABİL KUYRUK ÇIKTISI");

            while (stabilKuyruk.TryDequeue(out string gorev, out var oncelik))
            {
                Console.WriteLine($"Görev: {gorev} | Öncelik: {oncelik.Priority} | Sıra: {oncelik.Order}");
            }

            Console.WriteLine("\nKapatmak için bir tuşa basın");
            Console.ReadKey();
        }

        static void Ekle(PriorityQueue<string, (int, long)> queue, string eleman, int oncelik)
        {
            queue.Enqueue(eleman, (oncelik, eklenmeSayaci++));
        }
    }
}