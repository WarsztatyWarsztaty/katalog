using System;
using System.Collections.Generic;
using System.IO;
using katalog.Models;

namespace katalog.Services;

public class PozycjaService
{
    public string? ZnajdzPlikDanych()
    {
        // 1. Sprawdź relatywnie do katalogu roboczego
        string pathWorkingDir = Path.Combine(Directory.GetCurrentDirectory(), "dane", "pozycje.txt");
        if (File.Exists(pathWorkingDir))
            return pathWorkingDir;

        // 2. Sprawdź katalog wyjściowy aplikacji (AppContext.BaseDirectory)
        string pathBaseDir = Path.Combine(AppContext.BaseDirectory, "dane", "pozycje.txt");
        if (File.Exists(pathBaseDir))
            return pathBaseDir;

        // 3. Przeszukaj foldery nadrzędne (dla uruchomień deweloperskich z podkatalogów)
        string? current = AppContext.BaseDirectory;
        for (int i = 0; i < 5 && current != null; i++)
        {
            string candidate = Path.Combine(current, "dane", "pozycje.txt");
            if (File.Exists(candidate))
                return Path.GetFullPath(candidate);

            var parent = Directory.GetParent(current);
            current = parent?.FullName;
        }

        current = Directory.GetCurrentDirectory();
        for (int i = 0; i < 5 && current != null; i++)
        {
            string candidate = Path.Combine(current, "dane", "pozycje.txt");
            if (File.Exists(candidate))
                return Path.GetFullPath(candidate);

            var parent = Directory.GetParent(current);
            current = parent?.FullName;
        }

        return null;
    }

    public List<Pozycja> WczytajPozycje()
    {
        var wynik = new List<Pozycja>();
        var sciezka = ZnajdzPlikDanych();

        if (sciezka == null || !File.Exists(sciezka))
        {
            return wynik;
        }

        var linie = File.ReadAllLines(sciezka, System.Text.Encoding.UTF8);
        foreach (var linia in linie)
        {
            var trimmed = linia.Trim();
            if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("#"))
            {
                continue;
            }

            var czesci = trimmed.Split(';');
            if (czesci.Length >= 3)
            {
                string tytul = czesci[0].Trim();
                _ = int.TryParse(czesci[1].Trim(), out int rok);
                _ = int.TryParse(czesci[2].Trim(), out int ocena);

                wynik.Add(new Pozycja(tytul, rok, ocena));
            }
        }

        return wynik;
    }
}
