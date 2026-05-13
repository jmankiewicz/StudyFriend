using SQLite;
using StudyFriend.Models;

namespace StudyFriend.Services;

public interface IDatabaseService
{
    Task InitializeAsync();

    // Decks
    Task<List<Deck>> GetDecksAsync();
    Task<Deck?> GetDeckAsync(int id);
    Task<int> SaveDeckAsync(Deck deck);
    Task<int> DeleteDeckAsync(int id);

    // Flashcards
    Task<List<Flashcard>> GetFlashcardsAsync(int deckId);
    Task<Flashcard?> GetFlashcardAsync(int id);
    Task<List<Flashcard>> GetDueCardsAsync(int deckId, int limit = 50);
    Task<int> SaveFlashcardAsync(Flashcard card);
    Task<int> SaveFlashcardsBulkAsync(IEnumerable<Flashcard> cards);
    Task<int> DeleteFlashcardAsync(int id);

    // Reviews
    Task<int> SaveReviewLogAsync(ReviewLog log);
    Task<double> GetTotalKilometersAsync();
    Task<List<ReviewLog>> GetReviewLogsAsync(int? deckId = null, DateTime? since = null);
    Task<int> GetReviewCountTodayAsync();
}

public class DatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _db;
    private bool _initialized;

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_db != null && _initialized) return _db;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "studyfriend.db3");
        _db = new SQLiteAsyncConnection(dbPath,
            SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.SharedCache);

        await _db.CreateTableAsync<Deck>();
        await _db.CreateTableAsync<Flashcard>();
        await _db.CreateTableAsync<ReviewLog>();

        _initialized = true;
        return _db;
    }

    public Task InitializeAsync() => GetConnectionAsync();

    // ── Decks ──
    public async Task<List<Deck>> GetDecksAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<Deck>().OrderByDescending(d => d.CreatedAt).ToListAsync();
    }

    public async Task<Deck?> GetDeckAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.FindAsync<Deck>(id);
    }

    public async Task<int> SaveDeckAsync(Deck deck)
    {
        var db = await GetConnectionAsync();
        if (deck.Id == 0) return await db.InsertAsync(deck);
        return await db.UpdateAsync(deck);
    }

    public async Task<int> DeleteDeckAsync(int id)
    {
        var db = await GetConnectionAsync();
        await db.Table<Flashcard>().Where(c => c.DeckId == id).DeleteAsync();
        await db.Table<ReviewLog>().Where(r => r.DeckId == id).DeleteAsync();
        return await db.DeleteAsync<Deck>(id);
    }

    // ── Flashcards ──
    public async Task<List<Flashcard>> GetFlashcardsAsync(int deckId)
    {
        var db = await GetConnectionAsync();
        return await db.Table<Flashcard>().Where(c => c.DeckId == deckId).ToListAsync();
    }

    public async Task<Flashcard?> GetFlashcardAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.FindAsync<Flashcard>(id);
    }

    public async Task<List<Flashcard>> GetDueCardsAsync(int deckId, int limit = 50)
    {
        var db = await GetConnectionAsync();
        var now = DateTime.UtcNow;
        return await db.Table<Flashcard>()
            .Where(c => c.DeckId == deckId && c.DueDate <= now)
            .OrderBy(c => c.DueDate)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<int> SaveFlashcardAsync(Flashcard card)
    {
        var db = await GetConnectionAsync();
        if (card.Id == 0) return await db.InsertAsync(card);
        return await db.UpdateAsync(card);
    }

    public async Task<int> SaveFlashcardsBulkAsync(IEnumerable<Flashcard> cards)
    {
        var db = await GetConnectionAsync();
        return await db.InsertAllAsync(cards);
    }

    public async Task<int> DeleteFlashcardAsync(int id)
    {
        var db = await GetConnectionAsync();
        await db.Table<ReviewLog>().Where(r => r.FlashcardId == id).DeleteAsync();
        return await db.DeleteAsync<Flashcard>(id);
    }

    // ── Reviews ──
    public async Task<int> SaveReviewLogAsync(ReviewLog log)
    {
        var db = await GetConnectionAsync();
        return await db.InsertAsync(log);
    }

    public async Task<double> GetTotalKilometersAsync()
    {
        var db = await GetConnectionAsync();
        var sum = await db.ExecuteScalarAsync<double?>(
            "SELECT SUM(KilometersEarned) FROM ReviewLog");
        return sum ?? 0;
    }

    public async Task<List<ReviewLog>> GetReviewLogsAsync(int? deckId = null, DateTime? since = null)
    {
        var db = await GetConnectionAsync();
        var query = db.Table<ReviewLog>();
        if (deckId.HasValue) query = query.Where(r => r.DeckId == deckId.Value);
        if (since.HasValue) query = query.Where(r => r.ReviewedAt >= since.Value);
        return await query.OrderByDescending(r => r.ReviewedAt).ToListAsync();
    }

    public async Task<int> GetReviewCountTodayAsync()
    {
        var db = await GetConnectionAsync();
        var startOfDay = DateTime.UtcNow.Date;
        return await db.Table<ReviewLog>().Where(r => r.ReviewedAt >= startOfDay).CountAsync();
    }
}