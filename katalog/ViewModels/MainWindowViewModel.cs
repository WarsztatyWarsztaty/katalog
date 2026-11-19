using System.Collections.ObjectModel;
using katalog.Models;
using katalog.Services;

namespace katalog.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly PozycjaService _service;
    private Pozycja? _wybranaPozycja;
    private string _statusText = string.Empty;

    public ObservableCollection<Pozycja> Pozycje { get; } = new();

    public Pozycja? WybranaPozycja
    {
        get => _wybranaPozycja;
        set
        {
            if (SetProperty(ref _wybranaPozycja, value))
            {
                OnPropertyChanged(nameof(CzyWybranoPozycje));
                AktualizujStatus();
            }
        }
    }

    public bool CzyWybranoPozycje => WybranaPozycja != null;

    public string StatusText
    {
        get => _statusText;
        set => SetProperty(ref _statusText, value);
    }

    public MainWindowViewModel()
    {
        _service = new PozycjaService();
        WczytajDane();
    }

    public void WczytajDane()
    {
        Pozycje.Clear();
        var wczytane = _service.WczytajPozycje();
        foreach (var p in wczytane)
        {
            Pozycje.Add(p);
        }

        AktualizujStatus();
    }

    private void AktualizujStatus()
    {
        if (WybranaPozycja != null)
        {
            StatusText = $"Wybrano: \"{WybranaPozycja.Tytul}\" ({WybranaPozycja.Rok}) — ocena: {WybranaPozycja.Ocena}/10";
        }
        else
        {
            StatusText = Pozycje.Count > 0
                ? $"Załadowano pozycji: {Pozycje.Count}. Zaznacz pozycję, aby zobaczyć szczegóły."
                : "Brak danych lub nie znaleziono pliku dane/pozycje.txt.";
        }
    }
}

