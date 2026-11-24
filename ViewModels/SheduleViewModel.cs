using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Flowery.Controls.Scheduler.Models;
using ToirDesktop.Views;

namespace ToirDesktop.ViewModels;

public partial class SheduleViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;



    [ObservableProperty] public List<SheduleToItem> _tableShedule = new();


    [ObservableProperty] public List<SheduleToItem> _filteredShedule = new();
   
    public List<string> Statuses { get; } = new()
         {"запланировано", "назначено",
															"выполняется",
															"выполнено",
															"отменено",
															"просрочено", "все статусы"};

     [ObservableProperty] public string _selectedStatus = "все статусы";                                        

    public SheduleViewModel(MainWindowViewModel main)
    {
        _main = main;
        _ = LoadDataAsync();
        _ = ClearDateFiltred();
    }


    private async Task<string> LoadDataAsync()
    {
        // по идее в задании 1 дата, можно поменять на 1 параметр в апи
        var data = await ApiService.Instance.GetSheduleTo(new sheduleFiltersRequest(null, null, null, null));
        if (data == null)
        {
            return "error";
        }
        TableShedule = data;

        foreach(var item in TableShedule)
        {
            var date = DateTime.Parse(item.Date).Date;
            var today = DateTime.Today;

            if (date <= today)
            {
                item.Color = "rgb(255,0,0)";
            }
            if ((date - today).TotalDays <= 3)
            {
                item.Color = "rgb(255,255,0)";
            }
        }

        UpdateFilteredSchedule();

        Appointments = 
            data.Select(x => 
            
            //эти поля обязательны для отметок
            new AppointmentModel
            {
                Id = x.Id,
                Subject = $"{x.EqName} - {x.ToTitle}",
                Start = DateTime.Parse(x.Date).Date.AddHours(9),
                End = DateTime.Parse(x.Date).Date.AddHours(10)
            }
            ).ToList();


        return "";
    }



    [ObservableProperty] public DateTimeOffset? _selectedDate = DateTimeOffset.Now;

    [ObservableProperty] public List<AppointmentModel> _appointments;


    partial void OnSelectedDateChanged(DateTimeOffset? value)
    {
        Console.WriteLine(value);
        UpdateFilteredSchedule();
    }

    private void UpdateFilteredSchedule()
    {
        if (SelectedDate == null)
        {
            FilteredShedule = TableShedule;
            return;
        }

        FilteredShedule = TableShedule
            .Where(x =>
                DateTime.Parse(x.Date) == SelectedDate.Value.Date)
            .ToList();
    }
    
    public async Task<string> ClearDateFiltred()
    {
        var data = await ApiService.Instance.GetSheduleTo(new sheduleFiltersRequest(null, null, null, null));
        if (data == null)
        {
            return "error";
        }
        TableShedule = data;
        return "";
    }

    [RelayCommand]
    public async Task CreateSheduleItem()
    {
        var modal = new Window
        {
            Content = new CreateSheduleView
            {
                DataContext = new CreateSheduleViewModel(_main)
            },
            Title = "Создание записи ТО",
            Height = 450,
            Width = 350,
            WindowStartupLocation = WindowStartupLocation.CenterOwner

        };

        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            await modal.ShowDialog(desktop.MainWindow);
        }

        await LoadDataAsync();
    }


     [RelayCommand]
    public async Task CreateWoItem(SheduleToItem toItem)
    {
        var modal = new Window
        {
            Content = new CreateWoBySheduleView
            {
                DataContext = new CreateWoBySheduleViewModel(_main, toItem)
            },
            Title = "Создание заявки по записи ТО",
            Height = 450,
            Width = 350,
            WindowStartupLocation = WindowStartupLocation.CenterOwner

        };

        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            await modal.ShowDialog(desktop.MainWindow);
        }

        await LoadDataAsync();
    }

}