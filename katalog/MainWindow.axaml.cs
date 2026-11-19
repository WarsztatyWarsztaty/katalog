using System;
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
