using DJPM.App.ViewModels;

namespace DJPM.App.Pages;

public partial class EditorPage : ContentPage
{
    public EditorPage(EditorViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}


