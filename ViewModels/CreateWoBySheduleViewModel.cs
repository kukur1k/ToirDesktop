using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ToirDesktop.ViewModels;

public partial class CreateWoBySheduleViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    
      [ObservableProperty] public string _errorText = string.Empty;
       [ObservableProperty] public bool _hasError = false;

    [ObservableProperty] public EqTableItem _selectedTypeTo;
    [ObservableProperty] public string _selectedStartDate;
    [ObservableProperty] public string _selectedEndDate;
    [ObservableProperty] public string _reason;
    [ObservableProperty] public string _description;
    [ObservableProperty] public List<TypeToItem> _typesTo;
    string[] Prior {get; } = {"низкий", "средний", "высокий", "критический"};
    [ObservableProperty] public string _selectedPrior;
    [ObservableProperty] public SheduleToItem _sheduleItem;

    public CreateWoBySheduleViewModel(MainWindowViewModel main, SheduleToItem sheduleItem)
    {
        _main = main;
        SheduleItem = sheduleItem;
        SelectedStartDate = sheduleItem.Date;
    }


    [RelayCommand]
    public async Task<string> CreateWo()
    {
        var wo = new WorkOrderRequest(
            "плановая",
            SelectedPrior,
            "создана",
            Description,
            Reason,
            DateTime.Parse(SelectedStartDate),
            DateTime.Parse(SelectedEndDate)
        );

        var res = await ApiService.Instance.PostWoBySheduleItem(wo, SheduleItem.Id);
        Console.WriteLine(res);
        ErrorText = "запись создана";
        HasError = true;
        return res;
    }


}
