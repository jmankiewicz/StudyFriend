using StudyFriend.Drawables;
using StudyFriend.ViewModels;
using System.ComponentModel;

namespace StudyFriend.Views;

public partial class CosmicProgressPage : ContentPage
{
    private readonly CosmicProgressViewModel _vm;
    private readonly CosmicJourneyDrawable _drawable;

    public CosmicProgressPage(CosmicProgressViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
        _drawable = (CosmicJourneyDrawable)Resources["JourneyDrawable"];

        // Listen to VM's TotalKilometers changes and refresh canvas
        _vm.PropertyChanged += OnVmPropertyChanged;
    }

    private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CosmicProgressViewModel.TotalKilometers))
        {
            _drawable.TotalKilometers = _vm.TotalKilometers;
            JourneyView.Invalidate();
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();

        // Belt and suspenders - update drawable explicitly too
        _drawable.TotalKilometers = _vm.TotalKilometers;
        JourneyView.Invalidate();

        // Defer second invalidate to next layout pass (Android quirk)
        Dispatcher.Dispatch(() => JourneyView.Invalidate());
    }
}