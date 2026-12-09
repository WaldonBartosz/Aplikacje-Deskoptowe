abstract class Urzadzenie
{
    public bool CzyWlaczone = false;

    public void Wlacz()
    {
        CzyWlaczone = true;
    }

    public void Wylacz()
    {
        CzyWlaczone = false;
    }

    public abstract void ZwiekszUstawienie();
}
