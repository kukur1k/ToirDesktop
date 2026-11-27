using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ToirDesktop.ViewModels;

public partial class CreateSheduleViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    [ObservableProperty] public List<EqTableItem> _eqList;
    
    [ObservableProperty] public EqTableItem _selectedEq;
    [ObservableProperty] public List<TypeToItem> _typesTo;
    [ObservableProperty] public TypeToItem _selectedTypeTo;

    [ObservableProperty] public string _reason;

     [ObservableProperty] public DateTimeOffset? _selectedDate;

      [ObservableProperty] public string _errorText = string.Empty;
       [ObservableProperty] public bool _hasError = false;

    public CreateSheduleViewModel(MainWindowViewModel main)
    {
        // про бригаду напимано опционально, подумать
        _main = main;
        _ = LoadTypesTo();
        _ = LoadTableAsync();
    }

    public async Task<string?> LoadTypesTo()
    {
        var res = await ApiService.Instance.GetTypesTo();
        if (res is null)
        {
            return "error";
        }
        TypesTo = res;
        return "";
    }

    public async Task<string> LoadTableAsync()
    {  
        var res = await ApiService.Instance.GetTableEq("все статусы", "");
        if (res is null)
        {
            EqList = new List<EqTableItem?>();
            return "error";
        }
        EqList = res;
        return "";

    }

    [RelayCommand]
    public async Task<string> CreateSheduleItem()
    {  
        var req = new SheduleToRequest(DateOnly.Parse(SelectedDate?.ToString("yyyy-MM-dd")), SelectedTypeTo.Id, 1, Convert.ToInt32(SelectedEq.Id));
        var res = await ApiService.Instance.PostSheduleItemAsync(req);
        Console.WriteLine(res);
        ErrorText = "запись создана";
        HasError = true;
        return res;
    }

}
