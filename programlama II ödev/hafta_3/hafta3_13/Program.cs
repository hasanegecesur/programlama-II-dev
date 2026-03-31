using System;
using System.Collections.Generic;

namespace Hafta3_HashSet_Soru1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HashSet<int> ogrenciNumaralari = new HashSet<int>();

            for (int i = 1; i <= 8; i++)
            {
                Console.Write(i + ". öğrenci numarasını girin: ");
                int numara = int.Parse(Console.ReadLine());

                if (!ogrenciNumaralari.Add(numara))
                {
                    Console.WriteLine("Bu numara zaten vardı, eklenmedi.");
                }
            }

            Console.WriteLine("\nToplam benzersiz öğrenci sayısı: " + ogrenciNumaralari.Count);

            Console.Write("\nKontrol edilecek numarayı girin: ");
            int kontrolNo = int.Parse(Console.ReadLine());

            if (ogrenciNumaralari.Contains(kontrolNo))
            {
                Console.WriteLine("Öğrenci derste var.");
            }
            else
            {
                Console.WriteLine("Öğrenci derste yok.");
            }

            Console.ReadKey();
        }
    }
}