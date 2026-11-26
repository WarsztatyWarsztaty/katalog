
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using katalog.Models;

namespace katalog.Services;

public class PozycjaService
{
    private const int MaxParentSearchDepth = 10;
    private readonly string _filePath;

    public PozycjaService()
    {
        _filePath = ResolveDataFilePath();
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
            if (TryParseLine(linia, out var pozycja) && pozycja != null)
            {
                wynik.Add(pozycja);
            }
        }

        return wynik;
    }

    private static bool TryParseLine(string line, out Pozycja? item)
    {
        item = null;
        var trimmed = line.Trim();

        if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("#"))
        {
            return false;
        }

        var parts = trimmed.Split(';');
        if (parts.Length != 3)
        {
            return false;
        }

        string title = parts[0].Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            return false;
        }

        if (!int.TryParse(parts[1].Trim(), out int year) ||
            !int.TryParse(parts[2].Trim(), out int rating))
        {
            return false;
        }

        item = new Pozycja(title, year, rating);
        return true;
    }

    private static string ResolveDataFilePath()
    {
        string baseDir = NormalizeDirectory(AppContext.BaseDirectory);
        string currentDir = NormalizeDirectory(Directory.GetCurrentDirectory());

        string? workspaceRoot = FindWorkspaceRoot(currentDir) ?? FindWorkspaceRoot(baseDir);
        if (workspaceRoot != null)
        {
            string workspaceFile = BuildDataFilePath(workspaceRoot);
            if (File.Exists(workspaceFile))
            {
                return workspaceFile;
            }
        }

        return FindInParentDirectories(currentDir)
            ?? FindInParentDirectories(baseDir)
            ?? FindExistingFile(currentDir)
            ?? FindExistingFile(baseDir)
            ?? (workspaceRoot != null ? BuildDataFilePath(workspaceRoot) : BuildDataFilePath(currentDir));
    }

    private static string? FindInParentDirectories(string startDir)
    {
        string? current = Directory.GetParent(startDir)?.FullName;

        for (int i = 0; i < MaxParentSearchDepth && current != null; i++)
        {
            string candidate = BuildDataFilePath(current);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            current = Directory.GetParent(current)?.FullName;
        }

        return null;
    }

    private static string? FindExistingFile(string rootDir)
    {
        string candidate = BuildDataFilePath(rootDir);
        return File.Exists(candidate) ? candidate : null;
    }

    private static string? FindWorkspaceRoot(string startDir)
    {
        string? current = startDir;

        for (int i = 0; i < MaxParentSearchDepth && current != null; i++)
        {
            if (File.Exists(Path.Combine(current, "katalog.csproj")))
            {
                return Directory.GetParent(current)?.FullName;
            }

            current = Directory.GetParent(current)?.FullName;
        }

        return null;
    }

    private static string BuildDataFilePath(string rootDir)
    {
        return Path.Combine(rootDir, "dane", "pozycje.txt");
    }

    private static string NormalizeDirectory(string path)
    {
        return Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
    }
}
