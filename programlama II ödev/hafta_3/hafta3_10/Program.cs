using System;

namespace Hafta3_Tuple_Soru1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tuple<string, string, int, string> personInformation = new Tuple<string, string, int, string>("Ibrahim", "Seckin", 5, "Developer");

            Console.WriteLine(personInformation.Item1 + " " + personInformation.Item2 + " - " + personInformation.Item3 + " yıl - " + personInformation.Item4);

            Console.ReadKey();
        }
    }
}