using System;
using System.Collections.Generic;

namespace Hafta3_Queue_Soru3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<int> sayiKuyrugu = new Queue<int>();

            sayiKuyrugu.Enqueue(10);
            sayiKuyrugu.Enqueue(20);
            sayiKuyrugu.Enqueue(30);
            sayiKuyrugu.Enqueue(40);

            int[] dizi = new int[10];

            sayiKuyrugu.CopyTo(dizi, 3);

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("İndeks " + i + ": " + dizi[i]);
            }

            Console.WriteLine();

            while (sayiKuyrugu.Count > 0)
            {
                Console.WriteLine("Çıkan: " + sayiKuyrugu.Dequeue());
            }

            Console.ReadKey();
        }
    }
}