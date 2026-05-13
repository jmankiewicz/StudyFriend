using StudyFriend.ViewModels;

namespace StudyFriend.Views;

public partial class StudyPage : ContentPage
{
    private readonly StudyViewModel _vm;

    public StudyPage(StudyViewModel vm)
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