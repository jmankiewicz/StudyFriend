using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyFriend.Models;
using StudyFriend.Services;
using System.Collections.ObjectModel;
namespace StudyFriend.ViewModels;

public partial class DecksViewModel : ObservableObject
{
    private readonly IDatabaseService _db;

    public ObservableCollection<Deck> Decks { get; } = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool isEmpty;

    public DecksViewModel(IDatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            var decks = await _db.GetDecksAsync();

            // Refresh card counters for each deck
            foreach (var d in decks)
            {
                var cards = await _db.GetFlashcardsAsync(d.Id);
                d.TotalCards = cards.Count;
                d.NewCards = cards.Count(c => c.State == CardState.New);
                d.LearningCards = cards.Count(c => c.State == CardState.Learning || c.State == CardState.Relearning);
                d.ReviewCards = cards.Count(c => c.State == CardState.Review);

                var now = DateTime.UtcNow;
                d.DueToday = cards.Count(c => c.DueDate <= now);
            }

            Decks.Clear();
            foreach (var d in decks) Decks.Add(d);

            IsEmpty = Decks.Count == 0;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddDeckAsync()
    {
        var name = await Shell.Current.DisplayPromptAsync(
            "Nowa talia",
            "Podaj nazwę nowej talii:",
            accept: "Utwórz",
            cancel: "Anuluj",
            placeholder: "np. Angielski - czasowniki nieregularne",
            maxLength: 100);

        if (string.IsNullOrWhiteSpace(name)) return;

        var deck = new Deck
        {
            Name = name.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _db.SaveDeckAsync(deck);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteDeckAsync(Deck? deck)
    {
        if (deck == null) return;

        var confirm = await Shell.Current.DisplayAlert(
            "Usunąć talię?",
            $"Talia '{deck.Name}' wraz z wszystkimi fiszkami zostanie usunięta. Nie da się tego cofnąć.",
            "Usuń",
            "Anuluj");

        if (!confirm) return;

        await _db.DeleteDeckAsync(deck.Id);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task OpenDeckAsync(Deck? deck)
    {
        if (deck == null) return;
        await Shell.Current.GoToAsync($"deckDetail?DeckId={deck.Id}");
    }
}