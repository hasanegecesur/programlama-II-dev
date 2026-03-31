using System;
using System.Collections.Generic;

namespace Hafta2_Soru5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Parantez denge kontrolü için bir metin girin:");
            string metin = Console.ReadLine();

            if (IsBalanced(metin))
            {
                Console.WriteLine("Sonuç: Parantezler dengeli.");
            }
            else
            {
                Console.WriteLine("Sonuç: Parantezler dengeli DEĞİL!");
            }

            Console.WriteLine("\nKapatmak için bir tuşa basın...");
            Console.ReadKey();
        }

        static bool IsBalanced(string input)
        {
            Stack<char> parantezYigini = new Stack<char>();

            foreach (char karakter in input)
            {
                if (karakter == '(')
                {
                    parantezYigini.Push(karakter);
                }
                else if (karakter == ')')
                {
                    if (parantezYigini.Count == 0)
                    {
                        return false;
                    }
                    parantezYigini.Pop();
                }
            }
            return parantezYigini.Count == 0;
        }
    }
}