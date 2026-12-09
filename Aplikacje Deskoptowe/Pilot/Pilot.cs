using Pilot;

class Pilot
{
    private Urzadzenie urzadzenie;

    public Pilot(Urzadzenie pierwszeUrzadzenie)
    {
        urzadzenie = pierwszeUrzadzenie;
    }

    public void WybierzUrzadzenie(Urzadzenie noweUrzadzenie)
    {
        urzadzenie = noweUrzadzenie;
    }

    public void Wlacz()
    {
        urzadzenie.Wlacz();
    }

    public void Wylacz()
    {
        urzadzenie.Wylacz();
    }

    public void Zwieksz()
    {
        urzadzenie.ZwiekszUstawienie();
    }
}
