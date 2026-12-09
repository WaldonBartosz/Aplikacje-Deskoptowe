using Pilot;
using System;

class Program
{
    static void Main()
    {
        Lampa lampa = new Lampa();
        Wentylator wentylator = new Wentylator();

        Pilot pilot = new Pilot(lampa);

        pilot.Wlacz();
        pilot.Zwieksz();
        Console.WriteLine("Jasnosc lampy: " + lampa.Jasnosc + "%");

        pilot.Wylacz();
        pilot.Zwieksz();
        pilot.Wlacz();
        Console.WriteLine("Jasnosc lampy po ponownym wlaczeniu: " + lampa.Jasnosc + "%");

        pilot.WybierzUrzadzenie(wentylator);
        pilot.Wlacz();
        pilot.Zwieksz();
        pilot.Zwieksz();
        pilot.Zwieksz();
        Console.WriteLine("Bieg wentylatora: " + wentylator.Bieg);

        pilot.WybierzUrzadzenie(lampa);
        pilot.Zwieksz();
        Console.WriteLine("Koncowa jasnosc lampy: " + lampa.Jasnosc + "%");

        Console.ReadKey();
    }
}
