using System;

abstract class ZlecenieDruku
{
    public string Numer;
    public int LiczbaSztuk;
    public decimal CenaZaSztuke;

    public ZlecenieDruku(string numer, int liczbaSztuk, decimal cenaZaSztuke)
    {
        Numer = numer;
        LiczbaSztuk = liczbaSztuk;
        CenaZaSztuke = cenaZaSztuke;
    }

    public virtual decimal ObliczKoszt()
    {
        return LiczbaSztuk * CenaZaSztuke;
    }

    public abstract int ObliczCzasRealizacji();
}
