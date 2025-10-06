using DJPM.App.ViewModels;

namespace DJPM.App.Pages;

public partial class ImportPage : ContentPage
{
    public ImportPage(ImportViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}


