using StudyFriend.ViewModels;

namespace StudyFriend.Views;

public partial class ImportPage : ContentPage
{
    public ImportPage(ImportViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}