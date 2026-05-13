using SQLite;

namespace StudyFriend.Models;

public class Deck
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Cached counters - service updates them when cards change
    public int TotalCards { get; set; }
    public int NewCards { get; set; }
    public int LearningCards { get; set; }
    public int ReviewCards { get; set; }

    [Ignore]
    public int DueToday { get; set; }
}