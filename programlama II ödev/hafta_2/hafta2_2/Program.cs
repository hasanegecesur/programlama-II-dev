using System;
using System.Collections.Generic;

namespace Hafta2_Soru2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ters çevrilmesini istediğiniz kelimeyi girin: ");
            string kelime = Console.ReadLine();

            if (!string.IsNullOrEmpty(kelime))
            {
                string tersKelime = KelimeyiTersCevir(kelime);
                Console.WriteLine($"Kelimenin ters hali: {tersKelime}");
            }

            Console.WriteLine("\nKapatmak için bir tuşa basın...");
            Console.ReadKey();
        }

        static string KelimeyiTersCevir(string input)
        {
            Stack<char> harfYigini = new Stack<char>();

            foreach (char harf in input)
            {
                harfYigini.Push(harf);
            }

            string sonuc = "";


            while (harfYigini.Count > 0)
            {
                sonuc += harfYigini.Pop();
            }

            return sonuc;
        }
    }
}