# Katalog

Katalog to desktopowa aplikacja napisana w C# z wykorzystaniem Avalonia UI. Służy do przechowywania i przeglądania pozycji w katalogu.

## Funkcjonalności

- Wyświetlanie listy zapisanych pozycji.
- Podgląd szczegółów wybranej pozycji.
- Dodawanie nowych pozycji.
- Odczyt i zapis danych w pliku tekstowym.
- Prosty interfejs użytkownika w języku polskim.

## Technologie

- C#
- .NET
- Avalonia UI
- MVVM

## Struktura danych

Dane przechowywane są w pliku `dane/pozycje.txt`.

Każda pozycja zapisana jest w osobnym wierszu, a pola oddzielone są średnikami:

`tytuł;rok;ocena`

Przykład:

```text
Diuna;2021;8
Ronja, córka zbójnika;1981;10
Osada;2023;6
```

## Uruchomienie

1. Otwórz projekt w środowisku obsługującym .NET.
2. Przywróć wymagane zależności projektu.
3. Uruchom aplikację.

## Zasady projektu

Projekt posiada plik `AGENTS.md`, w którym opisane są zasady organizacji kodu, nazewnictwa i pracy z danymi.

## Status

Projekt powstał w ramach ćwiczeń programistycznych. Zawiera podstawowe funkcjonalności katalogu, a niektóre elementy mogą wymagać dalszego dopracowania i testów.