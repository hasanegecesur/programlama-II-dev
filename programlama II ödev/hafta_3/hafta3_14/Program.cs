using System;
using System.Collections.Generic;

namespace Hafta3_HashSet_Soru2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HashSet<int> etkinlikA = new HashSet<int> { 101, 102, 103, 104, 105 };
            HashSet<int> etkinlikB = new HashSet<int> { 104, 105, 106, 107 };

            HashSet<int> birlesim = new HashSet<int>(etkinlikA);
            birlesim.UnionWith(etkinlikB);
            Console.WriteLine("Tüm Katılımcılar (A ∪ B): " + string.Join(",", birlesim));

            HashSet<int> kesisim = new HashSet<int>(etkinlikA);
            kesisim.IntersectWith(etkinlikB);
            Console.WriteLine("Her İki Etkinliğe de Gelenler (A ∩ B): " + string.Join(",", kesisim));

            HashSet<int> fark = new HashSet<int>(etkinlikA);
            fark.ExceptWith(etkinlikB);
            Console.WriteLine("Sadece A Etkinliğine Gelenler (A \\ B): " + string.Join(",", fark));

            Console.ReadKey();
        }
    }
}