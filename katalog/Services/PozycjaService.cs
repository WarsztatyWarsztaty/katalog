
using System.Collections.Generic;
using System.IO;
using System.Text;
using katalog.Models;

namespace katalog.Services;

public class PozycjaService
{
    private readonly string _filePath;

    public PozycjaService()
    {
        _filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "dane",
            "pozycje.txt"
        );
    }

    public string ZnajdzPlikDanych()
    {
        return _filePath;
    }

    public List<Pozycja> WczytajPozycje()
    {
        var wynik = new List<Pozycja>();

        if (!File.Exists(_filePath))
        {
            return wynik;
        }

        var linie = File.ReadAllLines(_filePath, Encoding.UTF8);

        foreach (var linia in linie)
        {
            var trimmed = linia.Trim();

            if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("#"))
            {
                continue;
            }

            var czesci = trimmed.Split(';');

            if (czesci.Length != 3)
            {
                continue;
            }

            string tytul = czesci[0].Trim();

            if (int.TryParse(czesci[1].Trim(), out int rok) &&
                int.TryParse(czesci[2].Trim(), out int ocena))
            {
                wynik.Add(new Pozycja(tytul, rok, ocena));
            }
        }

        return wynik;
    }
}
