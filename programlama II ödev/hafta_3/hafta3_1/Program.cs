using System;
using System.Collections.Generic;

namespace Hafta3_Queue_Soru1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> bankaKuyrugu = new Queue<string>();

            bankaKuyrugu.Enqueue("Ali");
            bankaKuyrugu.Enqueue("Ayşe");
            bankaKuyrugu.Enqueue("Mehmet");
            bankaKuyrugu.Enqueue("Zeynep");

            Console.WriteLine(bankaKuyrugu.Peek());

            Console.WriteLine("Hizmet verildi: " + bankaKuyrugu.Dequeue());
            Console.WriteLine("Hizmet verildi: " + bankaKuyrugu.Dequeue());

            Console.WriteLine("\nKalan müşteri sayısı: " + bankaKuyrugu.Count);

            foreach (var kisi in bankaKuyrugu)
            {
                Console.WriteLine(kisi);
            }

            Console.ReadKey();
        }
    }
}