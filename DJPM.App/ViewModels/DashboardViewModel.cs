using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DJPM.Core.Models;
using DJPM.Core.Repositories;
using System.Collections.ObjectModel;

namespace DJPM.App.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly ISetListRepository _repository;

    [ObservableProperty]
    private bool _isBusy;

    public ObservableCollection<SetList> SetLists { get; } = new();

    public DashboardViewModel(ISetListRepository repository)
    {
        _repository = repository;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            SetLists.Clear();
            var items = await _repository.GetAllAsync(CancellationToken.None);
            foreach (var s in items)
            {
                SetLists.Add(s);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
}


