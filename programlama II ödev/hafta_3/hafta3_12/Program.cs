using System;

namespace Hafta3_Tuple_Soru3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            (int toplam, int fark, int carpim, double bolum) sonuc = Hesapla(10, 4);

            Console.WriteLine("Toplam: " + sonuc.toplam);
            Console.WriteLine("Bölüm: " + sonuc.bolum);

            Console.ReadKey();
        }

        private static (int, int, int, double) Hesapla(int a, int b)
        {
            return (a + b, a - b, a * b, (double)a / b);
        }
    }
}