using System;
using System.Collections.Generic; 

namespace Hafta2_HeapSoru1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var gorevKuyrugu = new PriorityQueue<string, int>();
 
            gorevKuyrugu.Enqueue("Raporu hazırla", 3);
            gorevKuyrugu.Enqueue("Acil sunucu hatasını çöz", 0);
            gorevKuyrugu.Enqueue("Mailleri yanıtla", 5);
            gorevKuyrugu.Enqueue("Kod incelemesi yap", 2);
            gorevKuyrugu.Enqueue("Veritabanı yedeği al", 1);
            gorevKuyrugu.Enqueue("Haftalık toplantıya katıl", 4);

            Console.WriteLine("--- Görevler Öncelik Sırasına Göre Çalıştırılıyor ---\n");

 
            while (gorevKuyrugu.TryDequeue(out string gorev, out int oncelik))
            {
                Console.WriteLine($"Çalışıyor: {gorev} (Öncelik Değeri: {oncelik})");
            }

            Console.WriteLine("\nBütün görevler tamamlandı. Kapatmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}