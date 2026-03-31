using System;

namespace Hafta3_Tuple_Soru2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var person = GetPerson(1);
            Console.WriteLine(person.isim + " " + person.soyisim + " - " + person.tecrube + " yıl - " + person.pozisyon);

            var person2 = GetPerson(2);
            Console.WriteLine(person2.isim + " " + person2.soyisim + " - " + person2.tecrube + " yıl - " + person2.pozisyon);

            Console.ReadKey();
        }

        private static (string isim, string soyisim, int tecrube, string pozisyon) GetPerson(int id)
        {
            if (id == 1)
                return ("Ibrahim", "Seckin", 5, "Developer");
            else if (id == 2)
                return ("Ayse", "Kaya", 2, "Tester");
            else
                return ("Bilinmiyor", "Bilinmiyor", 0, "N/A");
        }
    }
}