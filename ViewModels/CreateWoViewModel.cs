using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ToirDesktop.ViewModels;

public partial class CreateWoViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    
      [ObservableProperty] public string _errorText = string.Empty;
       [ObservableProperty] public bool _hasError = false;

    [ObservableProperty] public EqTableItem _selectedTypeTo;
    [ObservableProperty] public DateTimeOffset? _selectedStartDate;
    [ObservableProperty] public DateTimeOffset? _selectedEndDate;

    [ObservableProperty] public string _reason;

    [ObservableProperty] public List<EqTableItem> _eqList;
    
    [ObservableProperty] public EqTableItem _selectedEq;

    [ObservableProperty] public List<Brigade> _brigList;
    
    [ObservableProperty] public Brigade _selectedBrig;
    
    


   public async Task<string> LoadTableEqAsync()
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

    public async Task<string> LoadBrig()
    {  
        var res = await ApiService.Instance.GetBrigades();
        if (res is null)
        {
            BrigList = new List<Brigade?>();
            return "error";
        }
        BrigList = res;
        return "";

    }


    [ObservableProperty] public string _description;
    public string[] Prior {get; } = {"низкий", "средний", "высокий", "критический"};

    public string[] TypeWo {get; } = {"плановая", "аварийная", "текущая" };

    [ObservableProperty] public string _selectedTypeWo;

    [ObservableProperty] public string _selectedPrior;


    public CreateWoViewModel(MainWindowViewModel main)
    {
        _main = main;
        _ = LoadTableEqAsync();
        _ = LoadBrig();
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

        FullWorkOrderRequest wo = new FullWorkOrderRequest(
            SelectedTypeWo,
            SelectedPrior,
            "создана",
            Convert.ToInt32(SelectedEq.Id),
            SelectedBrig.Id,
            Description ?? "",
            SelectedTypeWo == "аварийная" ? Reason : null,
            DateTime.Parse(SelectedStartDate?.ToString("yyyy-MM-dd")),
            DateTime.Parse(SelectedEndDate?.ToString("yyyy-MM-dd"))
        );

       var res = await ApiService.Instance.PostWoItem(wo);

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
