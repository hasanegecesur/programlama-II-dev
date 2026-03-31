using System;
using System.Collections.Generic;

namespace Hafta3_HashSet_Soru3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HashSet<string> kullaniciYetkileri = new HashSet<string> { "Read", "Write", "Delete" };
            HashSet<string> gerekliYetkiler = new HashSet<string> { "Read", "Write" };

            Console.WriteLine("Delete yetkisi var mı: " + kullaniciYetkileri.Contains("Delete"));

            Console.Write("Kaldırılacak yetkiyi girin: ");
            string silinecekYetki = Console.ReadLine();
            kullaniciYetkileri.Remove(silinecekYetki);

            Console.WriteLine("Gerekli yetkilerle aynı mı: " + kullaniciYetkileri.SetEquals(gerekliYetkiler));

            kullaniciYetkileri.Clear();
            Console.WriteLine("Temizlik sonrası Count: " + kullaniciYetkileri.Count);

            Console.ReadKey();
        }
    }
}