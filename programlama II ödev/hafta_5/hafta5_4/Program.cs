using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(TersCevir("Hasan"));
        Console.ReadKey();
    }

    static string TersCevir(string metin)
    {
        if (metin.Length <= 1) return metin;
        return metin[metin.Length - 1] + TersCevir(metin.Substring(0, metin.Length - 1));
    }
}