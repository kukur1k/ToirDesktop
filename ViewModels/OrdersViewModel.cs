using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ToirDesktop.Views;

namespace ToirDesktop.ViewModels;

public partial class OrdersViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    public OrdersViewModel(MainWindowViewModel main)
    {
        _main = main;
        _ = LoadTableAsync();
    }

    [ObservableProperty] public List<TableOrderResponse?> _table = new();
    [ObservableProperty] public int _tableItemsCount = 0;

    public async Task<string> LoadTableAsync()
    {
       
        var res = await ApiService.Instance.GetTableOrders();
        if (res?.data is null)
        {
            Table = new List<TableOrderResponse?>();
            TableItemsCount = 0;
            return "error";
        }
        Table = res.data;
        return "";

    }

    
     [RelayCommand]
    public async Task CreateWoItem(SheduleToItem toItem)
    {
        var modal = new Window
        {
            Content = new CreateWoView
            {
                DataContext = new CreateWoViewModel(_main)
            },
            Title = "Создание заявки",
            Height = 550,
            Width = 400,
            WindowStartupLocation = WindowStartupLocation.CenterOwner

        };

        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            await modal.ShowDialog(desktop.MainWindow);
        }

        await LoadTableAsync();
    }

    [RelayCommand]
    public void GoToOrderCard(TableOrderResponse wo)
    {
        _main.GoToOrderCard(wo);
    }
}
