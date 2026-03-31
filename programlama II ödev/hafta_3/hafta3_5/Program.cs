using System;
using System.Collections.Generic;

namespace Hafta3_List_Soru2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> urunler = new List<string> { "Mouse", "Klavye", "Monitör", "Kulaklık", "Webcam" };

            Console.Write("Aranacak ürün adı: ");
            string urunAd = Console.ReadLine();

            if (urunler.Contains(urunAd))
            {
                Console.WriteLine("Ürün indeksi: " + urunler.IndexOf(urunAd));
            }

            Console.WriteLine("Geçerli indeks aralığı: 0 - " + (urunler.Count - 1));
            Console.Write("Silinecek indeks: ");
            int silinecekIndeks = int.Parse(Console.ReadLine());

            urunler.RemoveAt(silinecekIndeks);

            foreach (var urun in urunler)
            {
                Console.WriteLine(urun);
            }

            Console.ReadKey();
        }
    }
}