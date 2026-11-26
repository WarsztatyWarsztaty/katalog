
using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using katalog.ViewModels;

namespace katalog;

public partial class MainWindow : Window
{
    private Control? _listContent;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }

    private void OnCountClick(object? sender, RoutedEventArgs e)
    {
        var lines = File.ReadAllLines("dane/pozycje.txt");
        CountText.Text = $"Pozycji w pliku: {lines.Length}";
    }

    private void OnShowDetailsClick(object? sender, RoutedEventArgs e)
    {
        ShowDetails();
    }

    private void ShowDetails()
    {
        if (DataContext is MainWindowViewModel vm && vm.WybranaPozycja != null)
        {
            _listContent ??= Content as Control;
            var detailsView = new DetailsView(vm.WybranaPozycja);
            detailsView.BackRequested += OnBackRequested;
            Content = detailsView;
        }
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        ShowAdd();
    }

    private void ShowAdd()
    {
        _listContent ??= Content as Control;
        var addView = new AddItemView();
        addView.BackRequested += OnBackRequested;
        addView.ItemSaved += OnItemSaved;
        Content = addView;
    }

    private void OnItemSaved(object? sender, EventArgs e)
    {
        ShowList();
        RefreshData();
    }

    private void RefreshData()
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.WczytajDane();
        }
    }

    private void OnBackRequested(object? sender, EventArgs e)
    {
        ShowList();
    }

    private void ShowList()
    {
        if (_listContent != null)
        {
            Content = _listContent;
        }
    }
}
