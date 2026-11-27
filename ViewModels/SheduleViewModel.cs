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

    [ObservableProperty] public List<TypeToItem> _typesToList;
     [ObservableProperty] public TypeToItem? _selectedTypeTo;


    public SheduleViewModel(MainWindowViewModel main)
    {
        _main = main;
        _ = LoadDataAsync();
        _ = ClearDateFiltred();
        _ = LoadTypesToAsync();
    }


    [RelayCommand]
    public async void ClearFilters()
    {
        SelectedStatus = "все статусы";
        SelectedTypeTo = null;
        _ = LoadDataAsync();
    }

    partial void OnSelectedTypeToChanged(TypeToItem value)
    {
        _ = LoadDataAsync();
    }
    partial void OnSelectedStatusChanged(string value)
    {
        _ = LoadDataAsync();
    }
    partial void OnSelectedStartDateChanged(DateTimeOffset? value)
    {
         _ = LoadDataAsync();
    }
    partial void OnSelectedEndDateChanged(DateTimeOffset? value)
    {
         _ = LoadDataAsync();
    }

    private async Task<string> LoadTypesToAsync()
    {
        var res = await ApiService.Instance.GetTypesTo();
        if (res is null) return "error";
        TypesToList = res;
        return "";
    }


     [ObservableProperty] public DateTimeOffset? _selectedStartDate = null;
    [ObservableProperty] public DateTimeOffset? _selectedEndDate = null;

    private async Task<string> LoadDataAsync()
    {
        var typeTo = SelectedTypeTo?.Title;

        // по идее в задании 1 дата, можно поменять на 1 параметр в апи
        var data = await ApiService.Instance.GetSheduleTo(new sheduleFiltersRequest(
            SelectedStatus == "все статусы" ? null : SelectedStatus,
            typeTo,
            SelectedStartDate == null ? null : DateOnly.Parse(SelectedStartDate?.ToString("yyyy-MM-dd")),
            SelectedEndDate == null ? null : DateOnly.Parse(SelectedEndDate?.ToString("yyyy-MM-dd"))
        ));


         //может фильтровать прям здесь без параметров ендпоинта просто к null null накидывать linq, как будто так проще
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


    [ObservableProperty] public DateTimeOffset? _selectedDate = null;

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