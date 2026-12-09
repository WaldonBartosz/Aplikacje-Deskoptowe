namespace PrinterTaskConsoleApp;

// drukarka
internal class Printer
{
    // nazwa drukarki
    public string Name { get; set; }

    // ile jest papieru (prywatne)
    private int paperCount;

    // dostęp do papieru
    public int PaperCount
    {
        get
        {
            return paperCount; // podaj ile papieru
        }
        set
        {
            if (value >= 0)        // tylko 0 lub więcej
                paperCount = value;
        }
    }

    // tworzy drukarkę
    public Printer(string name, int paperCount)
    {
        Name = name;
        PaperCount = paperCount;
    }

    // drukuje strony: true = udało się, false = nie
    public bool Print(int pageCount)
    {
        // strony > 0 i czy wystarczy papieru
        if (pageCount > 0 && pageCount <= paperCount)
        {
            paperCount -= pageCount; // odejmuje papier
            return true;
        }

        return false;
    }
}