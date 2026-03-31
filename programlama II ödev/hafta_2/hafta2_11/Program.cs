using System;
using System.Collections.Generic;

namespace Hafta2_HeapSoru6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var noktalar = new List<(int x, int y)>
            {
                (3, 3), (1, 2), (5, 1), (0, 1), (2, 2), (10, 10)
            };

            int k = 3;
 
            var yakinlikKuyrugu = new PriorityQueue<(int x, int y), int>();

            foreach (var nokta in noktalar)
            {
                int uzaklikKaresi = (nokta.x * nokta.x) + (nokta.y * nokta.y);

                yakinlikKuyrugu.Enqueue(nokta, uzaklikKaresi);
            }

            Console.WriteLine($"Orijine en yakın {k} nokta sıralanıyor:\n");

            for (int i = 1; i <= k && yakinlikKuyrugu.Count > 0; i++)
            {
                var enYakin = yakinlikKuyrugu.Dequeue();
                Console.WriteLine($"{i}. Nokta: ({enYakin.x}, {enYakin.y})");
            }

            Console.WriteLine("\nKapatmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}