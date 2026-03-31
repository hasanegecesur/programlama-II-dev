using System;
using System.Collections.Generic;

namespace Hafta2_HeapSoru4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var aiKuyrugu = new PriorityQueue<string, int>();

            aiKuyrugu.Enqueue("Devriye Gez (Patrol)", 5);
            aiKuyrugu.Enqueue("Hedefi Takip Et (Chase)", 2);
            aiKuyrugu.Enqueue("Saldır (Attack)", 1);
            aiKuyrugu.Enqueue("Kaç (Run)", 0);

            Console.WriteLine("Yapay Zeka Karar Mekanizması Çalışıyor");

            while (aiKuyrugu.TryDequeue(out string gorev, out int oncelik))
            {
                Console.WriteLine($"[AI KARARI]: {gorev} - Öncelik Seviyesi: {oncelik}");
            }

            Console.WriteLine("\nBütün acil görevler yerine getirildi.");
            Console.WriteLine("Kapatmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}