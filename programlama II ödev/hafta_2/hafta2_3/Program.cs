using System;
using System.Collections.Generic;

namespace Hafta2_Soru3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> islemGecmisi = new Stack<string>();
            string komut = "";

            Console.WriteLine("İşlemler: Add, Remove, Update");
            Console.WriteLine("Geri almak için 'undo', çıkış için 'exit' yazın.\n");

            while (komut.ToLower() != "exit")
            {
                Console.Write("Yapılacak işlemi girin: ");
                komut = Console.ReadLine();

                if (komut.ToLower() == "undo")
                {
                    if (islemGecmisi.Count > 0)
                    {
                        string geriAlinan = islemGecmisi.Pop();
                        Console.WriteLine($"[GERİ ALINDI] Son yapılan '{geriAlinan}' işlemi iptal edildi.");
                    }
                    else
                    {
                        Console.WriteLine("Geri alınacak bir işlem bulunamadı.");
                    }
                }
                else if (komut.ToLower() == "add" || komut.ToLower() == "remove" || komut.ToLower() == "update")
                {
                    islemGecmisi.Push(komut);
                    Console.WriteLine($"'{komut}' işlemi başarıyla kaydedildi.");
                }
                else if (komut.ToLower() != "exit")
                {
                    Console.WriteLine("Geçersiz işlem! Lütfen Add, Remove veya Update yazın.");
                }

                Console.WriteLine($"Şu anki geçmişteki işlem sayısı: {islemGecmisi.Count}");
                Console.WriteLine("---------------------------------------------");
            }
        }
    }
}