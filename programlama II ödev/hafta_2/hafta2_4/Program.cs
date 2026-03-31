using System;
using System.Collections.Generic;

namespace Hafta2_Soru4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> sayilar = new Stack<int>();

            sayilar.Push(5);
            Console.WriteLine("Başlangıç sayısı: 5\n");

            for (int i = 1; i <= 10; i++)
            {
                if (sayilar.Count > 0)
                {
                    int ustteki = sayilar.Peek();

                    if (ustteki % 2 == 0)
                    {
                        int cikarilan = sayilar.Pop();
                        Console.WriteLine($"Adım {i}: {cikarilan} ÇİFT olduğu için POP edildi.");
                    }
                    else
                    {
                        int yeniSayi = ustteki + 1;
                        sayilar.Push(yeniSayi);
                        Console.WriteLine($"Adım {i}: {ustteki} TEK olduğu için {yeniSayi} PUSH edildi.");
                    }
                }
                else
                {
                    Console.WriteLine($"Adım {i}: Stack boşaldı, işlem yapılamıyor!");
                    break;
                }
            }

            Console.WriteLine("\nSon durumda yığındaki eleman sayısı: " + sayilar.Count);
            Console.WriteLine("Kapatmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}