using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


namespace ToirDesktop.ViewModels;

public partial class OrderCardViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    [ObservableProperty] public List<MaterialRequest?> _matherialList;

    public async Task<string> LoadHistoryMatherial()
    {
        var res = await ApiService.Instance.GetOrderMatherial(Convert.ToInt32(ThisOrder.Id));
        if (res is null)
        {
            MatherialList = new List<MaterialRequest?>();
            return "error";
        }
        MatherialList = res;
        return "success";
    }

    public TableOrderResponse ThisOrder {get; set;}

    [ObservableProperty] public List<Brigade> _brigList;
    [ObservableProperty] public Brigade _selectedNewBrigade;

    [ObservableProperty] public bool _hasError = false;
    [ObservableProperty] public string _errorText;

    public OrderCardViewModel(TableOrderResponse thisOrder, MainWindowViewModel main)
    {
        _main = main;
        ThisOrder = thisOrder;
        _ = LoadBrig();
        _ = LoadHistoryMatherial();
    }


    [RelayCommand]
    public async Task<string> EnterBrig()
    {
        if (SelectedNewBrigade is null)
        {
            ErrorText = "Новая бригада не выбрана";
            HasError = true;
            return "error";
        }

        var res = await ApiService.Instance.PostEnterBrigade(Convert.ToInt32(ThisOrder.Id), SelectedNewBrigade.Id);
        if (res.success)
        {
            ErrorText = "Брригада назначена";
            HasError = true;
        }
        else
        {
            ErrorText = res.message;
            HasError = true;
        }

        return "";
    }


    [RelayCommand]
    public async Task<string> CompleteOrder()
    {
        
        var res = await ApiService.Instance.PutCompleteWo(Convert.ToInt32(ThisOrder.Id));
        if (res.success)
        {
            ErrorText = "Заявка завершена";
            HasError = true;
        }
        else
        {
            ErrorText = res.message;
            HasError = true;
        }

        return "";
    }

    
    [RelayCommand]
    public async Task<string> CloseOrder()
    {
        
        var res = await ApiService.Instance.PutCloseWo(Convert.ToInt32(ThisOrder.Id));
        if (res.success)
        {
            ErrorText = "Заявка закрыта";
            HasError = true;
        }
        else
        {
            ErrorText = res.message;
            HasError = true;
        }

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


    


}
