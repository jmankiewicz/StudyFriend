using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyFriend.Models;
using StudyFriend.Services;
using System.Collections.ObjectModel;


namespace StudyFriend.ViewModels;

[QueryProperty(nameof(DeckId), "DeckId")]
[QueryProperty(nameof(DeckName), "DeckName")]
public partial class StudyViewModel : ObservableObject
{
    private readonly IDatabaseService _db;
    private readonly ISpacedRepetitionService _srs;
    private readonly Queue<Flashcard> _queue = new();

    [ObservableProperty]
    private int deckId;

    [ObservableProperty]
    private string deckName = string.Empty;

    [ObservableProperty]
    private Flashcard? currentCard;

    [ObservableProperty]
    private bool isAnswerVisible;

    [ObservableProperty]
    private bool isSessionFinished;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private int reviewedCount;

    [ObservableProperty]
    private int remainingCount;

    [ObservableProperty]
    private double sessionKilometers;

    [ObservableProperty]
    private string sessionSummary = string.Empty;

    // Preview labels for grade buttons (e.g. "1 dzień", "10 min")
    [ObservableProperty]
    private string againPreview = "";
    [ObservableProperty]
    private string hardPreview = "";
    [ObservableProperty]
    private string goodPreview = "";
    [ObservableProperty]
    private string easyPreview = "";

    public StudyViewModel(IDatabaseService db, ISpacedRepetitionService srs)
    {
        _db = db;
        _srs = srs;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsLoading || DeckId == 0) return;
        IsLoading = true;
        try
        {
            _queue.Clear();
            ReviewedCount = 0;
            SessionKilometers = 0;
            IsAnswerVisible = false;
            IsSessionFinished = false;

            var due = await _db.GetDueCardsAsync(DeckId, limit: 100);
            foreach (var c in due) _queue.Enqueue(c);

            RemainingCount = _queue.Count;
            NextCard();
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void ShowAnswer()
    {
        if (CurrentCard == null) return;
        IsAnswerVisible = true;
        UpdatePreviews();
    }

    [RelayCommand]
    private async Task GradeAsync(string gradeStr)
    {
        if (CurrentCard == null || !IsAnswerVisible) return;
        if (!Enum.TryParse<ReviewGrade>(gradeStr, out var grade)) return;

        var card = CurrentCard;
        var intervalBefore = card.Interval;
        var easeBefore = card.EaseFactor;

        var (updated, km) = _srs.ApplyGrade(card, grade);

        await _db.SaveFlashcardAsync(updated);
        await _db.SaveReviewLogAsync(new ReviewLog
        {
            FlashcardId = updated.Id,
            DeckId = DeckId,
            Grade = grade,
            IntervalBefore = intervalBefore,
            IntervalAfter = updated.Interval,
            EaseBefore = easeBefore,
            EaseAfter = updated.EaseFactor,
            KilometersEarned = km,
            ReviewedAt = DateTime.UtcNow
        });

        ReviewedCount++;
        SessionKilometers += km;

        // If card is still due in this session (learning steps in minutes), put it back
        if (updated.DueDate <= DateTime.UtcNow.AddMinutes(15) &&
            (updated.State == CardState.Learning || updated.State == CardState.Relearning))
        {
            _queue.Enqueue(updated);
        }

        IsAnswerVisible = false;
        RemainingCount = _queue.Count;
        NextCard();
    }

    [RelayCommand]
    private async Task FinishAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    private void NextCard()
    {
        if (_queue.Count == 0)
        {
            CurrentCard = null;
            IsSessionFinished = true;
            SessionSummary = $"Sesja zakończona!\n\n📚 {ReviewedCount} fiszek\n🚀 +{SessionKilometers:N0} km w kosmosie";
            return;
        }
        CurrentCard = _queue.Dequeue();
        IsAnswerVisible = false;
    }

    private void UpdatePreviews()
    {
        if (CurrentCard == null) return;

        // Simulate each grade on a copy to show what interval will look like
        AgainPreview = FormatInterval(SimulateGrade(ReviewGrade.Again));
        HardPreview = FormatInterval(SimulateGrade(ReviewGrade.Hard));
        GoodPreview = FormatInterval(SimulateGrade(ReviewGrade.Good));
        EasyPreview = FormatInterval(SimulateGrade(ReviewGrade.Easy));
    }

    private TimeSpan SimulateGrade(ReviewGrade grade)
    {
        if (CurrentCard == null) return TimeSpan.Zero;

        // Clone card so we don't mutate the original
        var clone = new Flashcard
        {
            Id = CurrentCard.Id,
            DeckId = CurrentCard.DeckId,
            Front = CurrentCard.Front,
            Back = CurrentCard.Back,
            State = CurrentCard.State,
            EaseFactor = CurrentCard.EaseFactor,
            Interval = CurrentCard.Interval,
            Repetitions = CurrentCard.Repetitions,
            Lapses = CurrentCard.Lapses,
            DueDate = CurrentCard.DueDate,
            CreatedAt = CurrentCard.CreatedAt,
            LastReviewedAt = CurrentCard.LastReviewedAt
        };

        var (updated, _) = _srs.ApplyGrade(clone, grade);
        return updated.DueDate - DateTime.UtcNow;
    }

    private static string FormatInterval(TimeSpan ts)
    {
        if (ts.TotalMinutes < 60) return $"{Math.Max(1, (int)ts.TotalMinutes)} min";
        if (ts.TotalHours < 24) return $"{(int)ts.TotalHours} h";
        if (ts.TotalDays < 30) return $"{(int)ts.TotalDays} dni";
        if (ts.TotalDays < 365) return $"{(int)(ts.TotalDays / 30)} mies.";
        return $"{(ts.TotalDays / 365):F1} lat";
    }
}