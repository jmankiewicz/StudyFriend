using StudyFriend.ViewModels;

namespace StudyFriend.Views;

public partial class DecksPage : ContentPage
{
    private readonly DecksViewModel _vm;

    public DecksPage(DecksViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}