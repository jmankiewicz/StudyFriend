using StudyFriend.ViewModels;

namespace StudyFriend.Views;

public partial class DeckDetailPage : ContentPage
{
    private readonly DeckDetailViewModel _vm;

    public DeckDetailPage(DeckDetailViewModel vm)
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