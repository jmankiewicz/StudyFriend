using SQLite;

namespace StudyFriend.Models;

public enum ReviewGrade
{
    Again = 0,  // forgot
    Hard = 1,
    Good = 2,
    Easy = 3
}

public class ReviewLog
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int FlashcardId { get; set; }

    public int DeckId { get; set; }
    public ReviewGrade Grade { get; set; }
    public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;

    public int IntervalBefore { get; set; }
    public int IntervalAfter { get; set; }
    public double EaseBefore { get; set; }
    public double EaseAfter { get; set; }

    // Distance earned for cosmic progress
    public double KilometersEarned { get; set; }
}