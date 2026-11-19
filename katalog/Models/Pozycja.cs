namespace katalog.Models;

public class Pozycja
{
    public string Tytul { get; set; } = string.Empty;
    public int Rok { get; set; }
    public int Ocena { get; set; }

    public Pozycja()
    {
    }

    public Pozycja(string tytul, int rok, int ocena)
    {
        Tytul = tytul;
        Rok = rok;
        Ocena = ocena;
    }
}

