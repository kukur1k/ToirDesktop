using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ToirDesktop.ViewModels;

public partial class CreateSheduleViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    [ObservableProperty] public List<EqTableItem> _eqList;
    [ObservableProperty] public List<TypeToItem> _typesTo;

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

}
