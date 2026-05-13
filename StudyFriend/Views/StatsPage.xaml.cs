using StudyFriend.Drawables;
using StudyFriend.ViewModels;
using System.ComponentModel;

namespace StudyFriend.Views;

public partial class StatsPage : ContentPage
{
    private readonly StatsViewModel _vm;
    private readonly ActivityChartDrawable _drawable;

    public StatsPage(StatsViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
        _drawable = (ActivityChartDrawable)Resources["ActivityDrawable"];
        _vm.PropertyChanged += OnVmPropertyChanged;
        _vm.Last30Days.CollectionChanged += (_, _) => RefreshChart();
    }

    private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(StatsViewModel.TotalReviews))
            RefreshChart();
    }

    private void RefreshChart()
    {
        _drawable.Days = _vm.Last30Days.ToList();
        ActivityChart.Invalidate();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
        RefreshChart();
    }
}