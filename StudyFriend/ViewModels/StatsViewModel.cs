using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyFriend.Models;
using StudyFriend.Services;
using System.Collections.ObjectModel;

namespace StudyFriend.ViewModels;

public partial class StatsViewModel : ObservableObject
{
    private readonly IDatabaseService _db;

    [ObservableProperty] private double totalKilometers;
    [ObservableProperty] private string totalKilometersDisplay = "0";
    [ObservableProperty] private int totalReviews;
    [ObservableProperty] private int totalCards;
    [ObservableProperty] private int currentStreak;
    [ObservableProperty] private int reviewsToday;
    [ObservableProperty] private int reviewsThisWeek;

    [ObservableProperty] private int againCount;
    [ObservableProperty] private int hardCount;
    [ObservableProperty] private int goodCount;
    [ObservableProperty] private int easyCount;
    [ObservableProperty] private double accuracyPercent;

    public ObservableCollection<DayActivity> Last30Days { get; } = new();
    public ObservableCollection<DeckStat> TopDecks { get; } = new();

    public StatsViewModel(IDatabaseService db) => _db = db;

    [RelayCommand]
    public async Task LoadAsync()
    {
        // Total km
        TotalKilometers = await _db.GetTotalKilometersAsync();
        TotalKilometersDisplay = FormatKm(TotalKilometers);

        // All reviews
        var allLogs = await _db.GetReviewLogsAsync();
        TotalReviews = allLogs.Count;

        // Cards count - sum across decks
        var decks = await _db.GetDecksAsync();
        TotalCards = 0;
        foreach (var d in decks)
        {
            var cards = await _db.GetFlashcardsAsync(d.Id);
            TotalCards += cards.Count;
        }

        // Today + this week
        var startOfDay = DateTime.UtcNow.Date;
        var startOfWeek = startOfDay.AddDays(-6);
        ReviewsToday = allLogs.Count(l => l.ReviewedAt >= startOfDay);
        ReviewsThisWeek = allLogs.Count(l => l.ReviewedAt >= startOfWeek);

        // Grade breakdown
        AgainCount = allLogs.Count(l => l.Grade == ReviewGrade.Again);
        HardCount = allLogs.Count(l => l.Grade == ReviewGrade.Hard);
        GoodCount = allLogs.Count(l => l.Grade == ReviewGrade.Good);
        EasyCount = allLogs.Count(l => l.Grade == ReviewGrade.Easy);

        var nonAgain = HardCount + GoodCount + EasyCount;
        AccuracyPercent = TotalReviews > 0
            ? Math.Round(nonAgain * 100.0 / TotalReviews, 1)
            : 0;

        // Streak: count consecutive days with at least 1 review (going backwards from today)
        CurrentStreak = ComputeStreak(allLogs);

        // 30-day activity histogram
        Last30Days.Clear();
        for (int i = 29; i >= 0; i--)
        {
            var day = DateTime.UtcNow.Date.AddDays(-i);
            var count = allLogs.Count(l => l.ReviewedAt.Date == day);
            Last30Days.Add(new DayActivity { Date = day, Count = count });
        }

        // Top decks by review count
        TopDecks.Clear();
        var deckStats = decks
            .Select(d => new DeckStat
            {
                Name = d.Name,
                CardCount = allLogs.Where(l => l.DeckId == d.Id).Select(l => l.FlashcardId).Distinct().Count(),
                ReviewCount = allLogs.Count(l => l.DeckId == d.Id),
                KilometersEarned = allLogs.Where(l => l.DeckId == d.Id).Sum(l => l.KilometersEarned)
            })
            .OrderByDescending(s => s.ReviewCount)
            .Take(5)
            .ToList();

        foreach (var s in deckStats) TopDecks.Add(s);
    }

    private static int ComputeStreak(List<ReviewLog> logs)
    {
        if (logs.Count == 0) return 0;

        var days = logs.Select(l => l.ReviewedAt.Date).Distinct().OrderByDescending(d => d).ToList();
        var today = DateTime.UtcNow.Date;

        // Streak counts only if last review was today or yesterday
        if (days[0] != today && days[0] != today.AddDays(-1)) return 0;

        int streak = 1;
        for (int i = 1; i < days.Count; i++)
        {
            if (days[i] == days[i - 1].AddDays(-1)) streak++;
            else break;
        }
        return streak;
    }

    private static string FormatKm(double km)
    {
        if (km >= 1_000_000) return $"{km / 1_000_000:N1} mln";
        if (km >= 1_000) return $"{km / 1_000:N1} tys.";
        return $"{km:N0}";
    }
}

public class DayActivity
{
    public DateTime Date { get; set; }
    public int Count { get; set; }
}

public class DeckStat
{
    public string Name { get; set; } = string.Empty;
    public int CardCount { get; set; }
    public int ReviewCount { get; set; }
    public double KilometersEarned { get; set; }
    public string KilometersDisplay => KilometersEarned >= 1000
        ? $"{KilometersEarned / 1000:N1} tys. km"
        : $"{KilometersEarned:N0} km";
}