using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;
using katalog.Services;

namespace katalog;

public partial class AddItemView : UserControl
{
    public event EventHandler? BackRequested;
    public event EventHandler? ItemSaved;

    public AddItemView()
    {
        InitializeComponent();
    }

    private void OnBackButtonClick(object? sender, RoutedEventArgs e)
    {
        NavigateBack();
    }

    private void NavigateBack()
    {
        BackRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnSaveButtonClick(object? sender, RoutedEventArgs e)
    {
        ProcessSave();
    }

    private void ProcessSave()
    {
        if (!ValidateFields(out string title, out int year, out int rating))
        {
            return;
        }

        SaveRecord(title, year, rating);
        NotifySaved();
    }

    private bool ValidateFields(out string title, out int year, out int rating)
    {
        title = TitleTextBox.Text?.Trim() ?? string.Empty;
        year = 0;
        rating = 0;

        if (string.IsNullOrWhiteSpace(title))
        {
            ShowError("Podaj tytuł pozycji.");
            return false;
        }

        if (!int.TryParse(YearTextBox.Text?.Trim(), out year) || year <= 0)
        {
            ShowError("Podaj poprawny rok wydania.");
            return false;
        }

        if (!int.TryParse(RatingTextBox.Text?.Trim(), out rating) || rating < 1 || rating > 10)
        {
            ShowError("Podaj ocenę w skali od 1 do 10.");
            return false;
        }

        ClearError();
        return true;
    }

    private void ShowError(string message)
    {
        ErrorTextBlock.Text = message;
        ErrorTextBlock.IsVisible = true;
    }

    private void ClearError()
    {
        ErrorTextBlock.Text = string.Empty;
        ErrorTextBlock.IsVisible = false;
    }

    private void SaveRecord(string title, int year, int rating)
    {
        string line = FormatLine(title, year, rating);
        AppendToFiles(line);
    }

    private string FormatLine(string title, int year, int rating)
    {
        string cleanTitle = title.Replace(';', ' ');
        return $"{cleanTitle};{year};{rating}";
    }

    private void AppendToFiles(string line)
    {
        var targetPaths = ResolveTargetPaths();
        foreach (var path in targetPaths)
        {
            AppendToFile(path, line);
        }
    }

    private List<string> ResolveTargetPaths()
    {
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        AddServicePath(paths);
        AddWorkspacePath(paths);
        AddWorkingDirectoryPath(paths);
        AddBaseDirectoryPath(paths);

        if (paths.Count == 0)
        {
            paths.Add(Path.Combine(Directory.GetCurrentDirectory(), "dane", "pozycje.txt"));
        }

        return paths.ToList();
    }

    private void AddServicePath(HashSet<string> paths)
    {
        var service = new PozycjaService();
        string? path = service.ZnajdzPlikDanych();
        if (!string.IsNullOrEmpty(path))
        {
            paths.Add(Path.GetFullPath(path));
        }
    }

    private void AddWorkspacePath(HashSet<string> paths)
    {
        string? current = Directory.GetCurrentDirectory();
        for (int i = 0; i < 5 && current != null; i++)
        {
            string candidate = Path.Combine(current, "dane", "pozycje.txt");
            if (File.Exists(candidate))
            {
                paths.Add(Path.GetFullPath(candidate));
            }
            current = Directory.GetParent(current)?.FullName;
        }
    }

    private void AddWorkingDirectoryPath(HashSet<string> paths)
    {
        string path = Path.Combine(Directory.GetCurrentDirectory(), "dane", "pozycje.txt");
        if (File.Exists(path))
        {
            paths.Add(Path.GetFullPath(path));
        }
    }

    private void AddBaseDirectoryPath(HashSet<string> paths)
    {
        string? current = AppContext.BaseDirectory;
        for (int i = 0; i < 5 && current != null; i++)
        {
            string candidate = Path.Combine(current, "dane", "pozycje.txt");
            if (File.Exists(candidate))
            {
                paths.Add(Path.GetFullPath(candidate));
            }
            current = Directory.GetParent(current)?.FullName;
        }
    }

    private void AppendToFile(string path, string line)
    {
        EnsureDirectoryExists(path);
        string content = File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : string.Empty;
        string prefix = NeedsLeadingNewline(content) ? Environment.NewLine : string.Empty;
        File.AppendAllText(path, prefix + line + Environment.NewLine, new UTF8Encoding(false));
    }

    private void EnsureDirectoryExists(string path)
    {
        string? dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
    }

    private bool NeedsLeadingNewline(string content)
    {
        return !string.IsNullOrEmpty(content) && !content.EndsWith('\n') && !content.EndsWith('\r');
    }

    private void NotifySaved()
    {
        ItemSaved?.Invoke(this, EventArgs.Empty);
    }
}
