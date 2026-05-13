using StudyFriend.Models;

namespace StudyFriend.Services;

public interface IImportService
{
    Task<ImportResult> ImportFromTextAsync(string text, int deckId);
    Task<ImportResult> ImportFromFileAsync(Stream fileStream, int deckId);
}

public class ImportResult
{
    public int Imported { get; set; }
    public int Skipped { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<Flashcard> Cards { get; set; } = new();
}

/// <summary>
/// Parses CSV-like flashcard files: "Question;Answer" per line.
/// - Quoted values: "Question with ; inside";"Answer"
/// - Lines starting with # are comments
/// - Empty lines skipped
/// - Both ; and \t accepted as delimiters (auto-detect per line)
/// </summary>
public class ImportService : IImportService
{
    private readonly IDatabaseService _db;

    public ImportService(IDatabaseService db) => _db = db;

    public async Task<ImportResult> ImportFromFileAsync(Stream fileStream, int deckId)
    {
        using var reader = new StreamReader(fileStream);
        var text = await reader.ReadToEndAsync();
        return await ImportFromTextAsync(text, deckId);
    }

    public async Task<ImportResult> ImportFromTextAsync(string text, int deckId)
    {
        var result = new ImportResult();
        if (string.IsNullOrWhiteSpace(text)) return result;

        var lines = text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
        var lineNumber = 0;

        foreach (var rawLine in lines)
        {
            lineNumber++;
            var line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith("#"))
            {
                result.Skipped++;
                continue;
            }

            var parsed = ParseLine(line);
            if (parsed == null)
            {
                result.Errors.Add($"Linia {lineNumber}: nie można sparsować '{Truncate(line, 40)}'");
                result.Skipped++;
                continue;
            }

            var (front, back) = parsed.Value;
            if (string.IsNullOrWhiteSpace(front) || string.IsNullOrWhiteSpace(back))
            {
                result.Errors.Add($"Linia {lineNumber}: pusta strona fiszki");
                result.Skipped++;
                continue;
            }

            result.Cards.Add(new Flashcard
            {
                DeckId = deckId,
                Front = front.Trim(),
                Back = back.Trim(),
                State = CardState.New,
                EaseFactor = 2.5,
                DueDate = DateTime.UtcNow
            });
        }

        if (result.Cards.Count > 0)
        {
            await _db.SaveFlashcardsBulkAsync(result.Cards);
            result.Imported = result.Cards.Count;
        }

        return result;
    }

    private (string front, string back)? ParseLine(string line)
    {
        char delimiter = line.Contains(';') ? ';' : line.Contains('\t') ? '\t' : ';';

        var parts = SplitRespectingQuotes(line, delimiter);
        if (parts.Count < 2) return null;

        var front = StripQuotes(parts[0]);
        // Join everything after first delimiter so back can contain the delimiter
        var back = StripQuotes(string.Join(delimiter, parts.Skip(1)));
        return (front, back);
    }

    private List<string> SplitRespectingQuotes(string line, char delimiter)
    {
        var result = new List<string>();
        var current = new System.Text.StringBuilder();
        var inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            var c = line[i];

            if (c == '"')
            {
                // Handle escaped quotes ""
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == delimiter && !inQuotes)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        result.Add(current.ToString());
        return result;
    }

    private static string StripQuotes(string s)
    {
        s = s.Trim();
        if (s.Length >= 2 && s.StartsWith("\"") && s.EndsWith("\""))
            return s.Substring(1, s.Length - 2);
        return s;
    }

    private static string Truncate(string s, int max) =>
        s.Length <= max ? s : s.Substring(0, max) + "...";
}