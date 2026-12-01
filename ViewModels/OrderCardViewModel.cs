using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ToirDesktop.ViewModels;

public partial class OrderCardViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;
    public TableOrderResponse Order { get; set; }
    [ObservableProperty] public List<MaterialRequest?> _matherialList;

    public OrderCardViewModel(MainWindowViewModel main, TableOrderResponse order)
    {
        _main = main;
        Order = order;
        _ = LoadHistoryMatherial();
    }   

    public async Task<string> LoadHistoryMatherial()
    {
        var res = await ApiService.Instance.GetOrderMatherial(Convert.ToInt32(Order.Id));
        if (res is null)
        {
            MatherialList = new List<MaterialRequest?>();
            return "error";
        }
        MatherialList = res;
        return "success";
    }
}
