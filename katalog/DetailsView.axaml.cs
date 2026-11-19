using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using katalog.Models;

namespace katalog;

public partial class DetailsView : UserControl
{
    public event EventHandler? BackRequested;

    public DetailsView()
    {
        InitializeComponent();
    }

    public DetailsView(Pozycja item) : this()
    {
        SetItem(item);
    }

    public void SetItem(Pozycja item)
    {
        DisplayTitle(item.Tytul);
        DisplayYear(item.Rok);
        DisplayRating(item.Ocena);
    }

    private void DisplayTitle(string title)
    {
        TitleTextBlock.Text = title;
    }

    private void DisplayYear(int year)
    {
        YearTextBlock.Text = year.ToString();
    }

    private void DisplayRating(int rating)
    {
        RatingTextBlock.Text = $"{rating}/10";
    }

    private void OnBackButtonClick(object? sender, RoutedEventArgs e)
    {
        NavigateBack();
    }

    private void NavigateBack()
    {
        BackRequested?.Invoke(this, EventArgs.Empty);
    }
}
