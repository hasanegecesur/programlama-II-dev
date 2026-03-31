using System;
using System.Collections.Generic;

namespace Hafta3_Dictionary_Soru3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> ogrenciBolum = new Dictionary<int, string>();

            ogrenciBolum.Add(1001, "Oyun Geliştirme");
            ogrenciBolum.Add(1002, "Yazılım");
            ogrenciBolum.Add(1003, "Grafik");
            ogrenciBolum.Add(1004, "Veri Bilimi");

            KeyValuePair<int, string>[] dizi = new KeyValuePair<int, string>[10];

            ((ICollection<KeyValuePair<int, string>>)ogrenciBolum).CopyTo(dizi, 3);

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(i + ": " + dizi[i].Key + " - " + dizi[i].Value);
            }

            ogrenciBolum.Clear();
            Console.WriteLine("\nCount: " + ogrenciBolum.Count);

            Console.ReadKey();
        }
    }
}