using SQLite;

namespace StudyFriend.Models;

public enum CardState
{
    New = 0,
    Learning = 1,
    Review = 2,
    Relearning = 3
}

public class Flashcard
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int DeckId { get; set; }

    public string Front { get; set; } = string.Empty;
    public string Back { get; set; } = string.Empty;

    // SM-2 fields
    public CardState State { get; set; } = CardState.New;
    public double EaseFactor { get; set; } = 2.5;       // SM-2 EF, starts at 2.5
    public int Interval { get; set; }                   // current interval in days
    public int Repetitions { get; set; }                // consecutive correct answers
    public int Lapses { get; set; }                     // times forgotten

    public DateTime DueDate { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastReviewedAt { get; set; }
}