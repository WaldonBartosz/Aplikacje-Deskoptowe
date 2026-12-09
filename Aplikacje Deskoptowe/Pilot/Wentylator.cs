class Wentylator : Urzadzenie
{
    public int Bieg = 1;

    public override void ZwiekszUstawienie()
    {
        if (CzyWlaczone && Bieg < 3)
        {
            Bieg++;
        }
    }
}
