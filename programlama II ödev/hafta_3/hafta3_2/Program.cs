using System;
using System.Collections.Generic;

namespace Hafta3_Queue_Soru2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<int> stokKuyrugu = new Queue<int>();

            stokKuyrugu.Enqueue(101);
            stokKuyrugu.Enqueue(203);
            stokKuyrugu.Enqueue(305);
            stokKuyrugu.Enqueue(407);
            stokKuyrugu.Enqueue(509);

            Console.Write("Aranacak ürün kodunu girin: ");
            int arananKod = int.Parse(Console.ReadLine());

            if (stokKuyrugu.Contains(arananKod))
            {
                Console.WriteLine("Ürün mevcut");
            }
            else
            {
                Console.WriteLine("Ürün yok");
            }

            stokKuyrugu.Clear();
            Console.WriteLine("Temizlik sonrası eleman sayısı: " + stokKuyrugu.Count);

            Console.ReadKey();
        }
    }
}