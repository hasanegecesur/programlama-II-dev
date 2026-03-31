using System;
using System.Collections.Generic;

namespace Hafta3_Dictionary_Soru2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> stokTakibi = new Dictionary<string, int>();

            stokTakibi.Add("Kalem", 20);
            stokTakibi.Add("Defter", 0);
            stokTakibi.Add("Silgi", 50);
            stokTakibi.Add("Kitap", 8);

            Console.Write("Ürün adı girin: ");
            string urun = Console.ReadLine();

            if (stokTakibi.ContainsKey(urun))
            {
                Console.WriteLine("Stok: " + stokTakibi[urun]);
            }
            else
            {
                Console.WriteLine("Ürün yok");
            }

            Console.WriteLine("Stoku biten ürün var mı: " + stokTakibi.ContainsValue(0));
            Console.WriteLine("Toplam ürün çeşidi: " + stokTakibi.Count);

            Console.ReadKey();
        }
    }
}