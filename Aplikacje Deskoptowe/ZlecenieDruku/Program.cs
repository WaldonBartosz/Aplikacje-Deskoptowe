using System;
using System.Collections.Generic;
using ZlecenieDruku;

class Program
{
    static void WyswietlPodsumowanie(ZlecenieDruku zlecenie)
    {
        Console.WriteLine("Numer: " + zlecenie.Numer);
        Console.WriteLine("Koszt: " + zlecenie.ObliczKoszt() + " zl");
        Console.WriteLine("Czas realizacji: " + zlecenie.ObliczCzasRealizacji() + " min");
        Console.WriteLine();
    }

    static void Main()
    {
        List<ZlecenieDruku> lista = new List<ZlecenieDruku>();

        lista.Add(new DrukDokumentu("D-101", 45, 0.30m));
        lista.Add(new DrukPlakatu("P-102", 4, 18.00m));
        lista.Add(new DrukDokumentu("D-103", 20, 0.30m));

        foreach (ZlecenieDruku zlecenie in lista)
        {
            WyswietlPodsumowanie(zlecenie);
        }

        Console.ReadKey();
    }
}