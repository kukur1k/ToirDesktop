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
    [ObservableProperty] public DateTimeOffset? _selectedStartDate;
    [ObservableProperty] public DateTimeOffset? _selectedEndDate;

    // [ObservableProperty] public string _reason; он только для аварийных, ткт не нужен
    [ObservableProperty] public string _description;
    [ObservableProperty] public List<TypeToItem> _typesTo;
    public string[] Prior {get; } = {"низкий", "средний", "высокий", "критический"};
    [ObservableProperty] public string _selectedPrior;
    [ObservableProperty] public SheduleToItem _sheduleItem;

    public CreateWoBySheduleViewModel(MainWindowViewModel main, SheduleToItem sheduleItem)
    {
        _main = main;
        SheduleItem = sheduleItem;
        SelectedStartDate = DateTimeOffset.Parse(sheduleItem.Date);
    }


    [RelayCommand]
    public async Task<WorkOrder?> CreateWo()
    {
         try
    {
        if (string.IsNullOrWhiteSpace(SelectedStartDate?.ToString("yyyy-MM-dd")) ||
            string.IsNullOrWhiteSpace(SelectedEndDate?.ToString("yyyy-MM-dd")))
        {
            ErrorText = "Укажите даты начала и окончания";
            HasError = true;
            return null;
        }

        if (string.IsNullOrWhiteSpace(SelectedPrior))
        {
            ErrorText = "Выберите приоритет";
            HasError = true;
            return null;
        }

        var wo = new WorkOrderRequest(
            "плановая",
            SelectedPrior,
            "создана",
            Description ?? "",
            null,
            DateTime.Parse(SelectedStartDate?.ToString("yyyy-MM-dd")),
            DateTime.Parse(SelectedEndDate?.ToString("yyyy-MM-dd"))
        );

        var res = await ApiService.Instance.PostWoBySheduleItem(wo, SheduleItem.Id);

        if (res is null)
        {
            ErrorText = "Сервер не вернул ответ";
            HasError = true;
            return null;
        }

        if (res.success != true)
        {
            ErrorText = res.message ?? "Ошибка создания заявки";
            HasError = true;
            return res.data;
        }

        ErrorText = "Заявка создана";
        HasError = true;
        return res.data;
    }
    catch (Exception ex)
    {
        ErrorText = ex.Message;
        HasError = true;
        return null;
    }


    }
}
