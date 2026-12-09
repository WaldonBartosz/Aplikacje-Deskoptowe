using Pilot;

class Lampa : Urzadzenie
{
    public int Jasnosc = 25;

    public override void ZwiekszUstawienie()
    {
        if (CzyWlaczone && Jasnosc < 100)
        {
            Jasnosc += 25;
        }
    }
}
