using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyFriend.Models;
using StudyFriend.Services;
using System.Collections.ObjectModel;


namespace StudyFriend.ViewModels;

[QueryProperty(nameof(DeckId), "DeckId")]
public partial class DeckDetailViewModel : ObservableObject
{
    private readonly IDatabaseService _db;

    public ObservableCollection<Flashcard> Flashcards { get; } = new();

    [ObservableProperty]
    private int deckId;

    [ObservableProperty]
    private Deck? deck;

    [ObservableProperty]
    private string deckName = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool isEmpty;

    [ObservableProperty]
    private int dueCount;

    public DeckDetailViewModel(IDatabaseService db)
    {
        _db = db;
    }

    partial void OnDeckIdChanged(int value)
    {
        // When the page receives DeckId via navigation, load the data
        _ = LoadAsync();
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy || DeckId == 0) return;
        IsBusy = true;
        try
        {
            Deck = await _db.GetDeckAsync(DeckId);
            if (Deck == null) return;

            DeckName = Deck.Name;

            var cards = await _db.GetFlashcardsAsync(DeckId);
            Flashcards.Clear();
            foreach (var c in cards.OrderByDescending(c => c.CreatedAt))
                Flashcards.Add(c);

            var now = DateTime.UtcNow;
            DueCount = cards.Count(c => c.DueDate <= now);
            IsEmpty = Flashcards.Count == 0;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddCardAsync()
    {
        var front = await Shell.Current.DisplayPromptAsync(
            "Nowa fiszka",
            "Pytanie / przód:",
            accept: "Dalej",
            cancel: "Anuluj",
            placeholder: "np. Co to jest fotosynteza?",
            maxLength: 500);

        if (string.IsNullOrWhiteSpace(front)) return;

        var back = await Shell.Current.DisplayPromptAsync(
            "Nowa fiszka",
            "Odpowiedź / tył:",
            accept: "Zapisz",
            cancel: "Anuluj",
            placeholder: "np. Proces przemiany energii świetlnej...",
            maxLength: 1000);

        if (string.IsNullOrWhiteSpace(back)) return;

        var card = new Flashcard
        {
            DeckId = DeckId,
            Front = front.Trim(),
            Back = back.Trim(),
            State = CardState.New,
            EaseFactor = 2.5,
            DueDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        await _db.SaveFlashcardAsync(card);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteCardAsync(Flashcard? card)
    {
        if (card == null) return;

        var confirm = await Shell.Current.DisplayAlert(
            "Usunąć fiszkę?",
            $"„{Truncate(card.Front, 50)}” zostanie usunięta.",
            "Usuń",
            "Anuluj");

        if (!confirm) return;

        await _db.DeleteFlashcardAsync(card.Id);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task StartStudyAsync()
    {
        if (DueCount == 0)
        {
            await Shell.Current.DisplayAlert(
                "Brak fiszek do nauki",
                "Wszystkie fiszki w tej talii są już opanowane na dziś. Wróć później albo dodaj nowe.",
                "OK");
            return;
        }
        await Shell.Current.GoToAsync($"study?DeckId={DeckId}&DeckName={Uri.EscapeDataString(Deck?.Name ?? "")}");
    }

    [RelayCommand]
    private async Task ImportAsync()
    {
        await Shell.Current.GoToAsync($"import?DeckId={DeckId}&DeckName={Uri.EscapeDataString(Deck?.Name ?? "")}");
    }

    private static string Truncate(string s, int max) =>
        s.Length <= max ? s : s.Substring(0, max) + "...";
}