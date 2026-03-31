using System;
using System.Collections.Generic;

namespace Hafta3_Dictionary_Soru1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> rehber = new Dictionary<string, string>();

            rehber.Add("Ali Yılmaz", "05550000001");
            rehber.Add("Ayşe Kaya", "05550000002");
            rehber.Add("Mehmet Demir", "05550000003");

            Console.Write("İsim girin: ");
            string isim = Console.ReadLine();

            if (rehber.ContainsKey(isim))
            {
                Console.WriteLine("Bu kişi zaten var, numarasını güncelleyin.");
                Console.Write("Yeni numara: ");
                string yeniNo = Console.ReadLine();
                rehber[isim] = yeniNo;
            }
            else
            {
                Console.Write("Telefon numarası girin: ");
                string telNo = Console.ReadLine();
                rehber.Add(isim, telNo);
            }

            Console.Write("Silinecek ismi girin: ");
            string silinecekIsim = Console.ReadLine();

            if (rehber.ContainsKey(silinecekIsim))
            {
                rehber.Remove(silinecekIsim);
            }

            Console.WriteLine("\nToplam Kayıt Sayısı: " + rehber.Count);
            foreach (var kayit in rehber)
            {
                Console.WriteLine(kayit.Key + " -> " + kayit.Value);
            }

            Console.ReadKey();
        }
    }
}