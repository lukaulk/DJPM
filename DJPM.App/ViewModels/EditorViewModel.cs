using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DJPM.Core.Models;
using DJPM.Core.Repositories;
using System.Collections.ObjectModel;

namespace DJPM.App.ViewModels;

public partial class EditorViewModel : ObservableObject
{
    private readonly ISetListRepository _repository;

    [ObservableProperty]
    private SetList _current = new() { Name = "Novo Set" };

    public ObservableCollection<TrackEntry> Tracks => Current.Tracks;

    public EditorViewModel(ISetListRepository repository)
    {
        _repository = repository;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        await _repository.SaveAsync(Current, CancellationToken.None);
    }

    [RelayCommand]
    private void AddTrack(TrackEntry track)
    {
        Tracks.Add(track);
    }

    [RelayCommand]
    private void RemoveTrack(TrackEntry track)
    {
        Tracks.Remove(track);
    }
}


