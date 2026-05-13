using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyFriend.Models;
using StudyFriend.Services;
using System.Collections.ObjectModel;

namespace StudyFriend.ViewModels;

public partial class CosmicProgressViewModel : ObservableObject
{
    private readonly IDatabaseService _db;

    public ObservableCollection<MilestoneVm> Milestones { get; } = new();

    [ObservableProperty]
    private double totalKilometers;

    [ObservableProperty]
    private string totalKilometersDisplay = "0 km";

    [ObservableProperty]
    private string currentMilestoneName = "Ziemia";

    [ObservableProperty]
    private string currentMilestoneEmoji = "🌍";

    [ObservableProperty]
    private string currentMilestoneDesc = "Twoja podróż się zaczyna.";

    [ObservableProperty]
    private string nextMilestoneName = "Niska orbita";

    [ObservableProperty]
    private string nextMilestoneEmoji = "🛰️";

    [ObservableProperty]
    private string distanceToNext = "400 km";

    [ObservableProperty]
    private double progressToNext;

    [ObservableProperty]
    private int reviewCountToday;

    [ObservableProperty]
    private bool isFinalDestination;

    public CosmicProgressViewModel(IDatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        var totalKm = await _db.GetTotalKilometersAsync();
        TotalKilometers = totalKm;
        TotalKilometersDisplay = FormatKilometers(totalKm);

        ReviewCountToday = await _db.GetReviewCountTodayAsync();

        var current = CosmicMilestones.GetCurrent(totalKm);
        CurrentMilestoneName = current.Name;
        CurrentMilestoneEmoji = current.Emoji;
        CurrentMilestoneDesc = current.Description;

        var next = CosmicMilestones.GetNext(totalKm);
        if (next != null)
        {
            NextMilestoneName = next.Name;
            NextMilestoneEmoji = next.Emoji;
            DistanceToNext = FormatKilometers(next.DistanceKm - totalKm);
            ProgressToNext = CosmicMilestones.GetProgressToNext(totalKm);
            IsFinalDestination = false;
        }
        else
        {
            IsFinalDestination = true;
            NextMilestoneName = "Mistrzowski poziom!";
            NextMilestoneEmoji = "🏆";
            DistanceToNext = "Dotarłeś na koniec wszechświata";
            ProgressToNext = 1.0;
        }

        // Build milestones list
        Milestones.Clear();
        foreach (var m in CosmicMilestones.All)
        {
            var reached = totalKm >= m.DistanceKm;
            Milestones.Add(new MilestoneVm
            {
                Name = m.Name,
                Emoji = m.Emoji,
                Description = m.Description,
                DistanceDisplay = m.DistanceKm == 0 ? "Start" : FormatKilometers(m.DistanceKm),
                Color = m.Color,
                IsReached = reached,
                IsCurrent = m.Name == current.Name && !IsFinalDestination,
                Opacity = reached ? 1.0 : 0.45
            });
        }
    }

    private static string FormatKilometers(double km)
    {
        if (km >= 1_000_000) return $"{km / 1_000_000:N1} mln km";
        if (km >= 1_000) return $"{km / 1_000:N1} tys. km";
        return $"{km:N0} km";
    }
}

public partial class MilestoneVm : ObservableObject
{
    public string Name { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DistanceDisplay { get; set; } = string.Empty;
    public string Color { get; set; } = "#FFFFFF";
    public bool IsReached { get; set; }
    public bool IsCurrent { get; set; }
    public double Opacity { get; set; } = 1.0;
}