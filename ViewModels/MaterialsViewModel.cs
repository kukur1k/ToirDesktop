using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ToirDesktop.ViewModels;

public partial class MaterialsViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    [ObservableProperty] public string _searchStr = string.Empty;

    [ObservableProperty] public List<Materials?> _matherialList;
    public MaterialsViewModel(MainWindowViewModel main)
    {
        _main = main;
        _ = LoadMaterials();
    }

    partial void OnSearchStrChanged(string value)
    {
        _ = LoadMaterials(value);
    }

    public async Task<string?> LoadMaterials(string? searchStr = "")
    {
        var res = await ApiService.Instance.GetMaterials();
        if (res is null)
        {
            MatherialList = new List<Materials?>();
            return "error";
        }
        MatherialList = res;
        if (!string.IsNullOrEmpty(searchStr))
        {
            MatherialList = res.Where(x => x.Name.ToLower().Contains(searchStr.ToLower())).ToList();
        }
        return "";
    }
    
}
