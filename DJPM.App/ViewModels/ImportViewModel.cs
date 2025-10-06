using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DJPM.Core.Services.Abstractions;

namespace DJPM.App.ViewModels;

public partial class ImportViewModel : ObservableObject
{
    private readonly IDriveService _driveService;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private IReadOnlyList<RemovableDrive> _drives = Array.Empty<RemovableDrive>();

    public ImportViewModel(IDriveService driveService)
    {
        _driveService = driveService;
    }

    [RelayCommand]
    public async Task ScanDrivesAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            Drives = await _driveService.GetRemovableDrivesAsync(CancellationToken.None);
        }
        finally
        {
            IsBusy = false;
        }
    }
}


