using CommunityToolkit.Mvvm.ComponentModel;
using DJPM.Core.Services.Abstractions;

namespace DJPM.App.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly IFileService _fileService;

    [ObservableProperty]
    private string _rootFolder;

    public SettingsViewModel(IFileService fileService)
    {
        _fileService = fileService;
        _rootFolder = _fileService.GetDefaultRootFolder();
    }
}


