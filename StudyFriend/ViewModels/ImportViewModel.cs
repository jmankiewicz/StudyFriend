using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyFriend.Models;
using StudyFriend.Services;

namespace StudyFriend.ViewModels;

[QueryProperty(nameof(DeckId), "DeckId")]
[QueryProperty(nameof(DeckName), "DeckName")]
public partial class ImportViewModel : ObservableObject
{
    private readonly IImportService _importService;

    [ObservableProperty]
    private int deckId;

    [ObservableProperty]
    private string deckName = string.Empty;

    [ObservableProperty]
    private string pasteText = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private bool hasResult;

    public ImportViewModel(IImportService importService)
    {
        _importService = importService;
    }

    [RelayCommand]
    private async Task PickFileAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        StatusMessage = "Wybieram plik...";
        HasResult = false;

        try
        {
            var customType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.Android, new[] { "text/plain", "text/csv", "application/octet-stream" } }
            });

            var options = new PickOptions
            {
                PickerTitle = "Wybierz plik z fiszkami (.txt)",
                FileTypes = customType
            };

            var file = await FilePicker.Default.PickAsync(options);
            if (file == null)
            {
                StatusMessage = string.Empty;
                return;
            }

            using var stream = await file.OpenReadAsync();
            var result = await _importService.ImportFromFileAsync(stream, DeckId);

            ShowResult(result, file.FileName);
        }
        catch (Exception ex)
        {
            StatusMessage = $"❌ Błąd: {ex.Message}";
            HasResult = true;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ImportPastedAsync()
    {
        if (IsBusy) return;
        if (string.IsNullOrWhiteSpace(PasteText))
        {
            await Shell.Current.DisplayAlert("Pusto", "Wklej tekst z fiszkami w formacie Pytanie;Odpowiedź", "OK");
            return;
        }

        IsBusy = true;
        StatusMessage = "Importuję...";
        HasResult = false;
        try
        {
            var result = await _importService.ImportFromTextAsync(PasteText, DeckId);
            ShowResult(result, "wklejony tekst");
            if (result.Imported > 0) PasteText = string.Empty;
        }
        catch (Exception ex)
        {
            StatusMessage = $"❌ Błąd: {ex.Message}";
            HasResult = true;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    private void ShowResult(ImportResult result, string source)
    {
        var lines = new List<string>
        {
            $"✅ Zaimportowano: {result.Imported} fiszek",
            $"📂 Źródło: {source}"
        };

        if (result.Skipped > 0)
            lines.Add($"⏭️ Pominięto: {result.Skipped} linii (puste, komentarze lub błędne)");

        if (result.Errors.Count > 0)
        {
            lines.Add("");
            lines.Add("⚠️ Błędy:");
            foreach (var err in result.Errors.Take(5))
                lines.Add($"  • {err}");
            if (result.Errors.Count > 5)
                lines.Add($"  • ...i {result.Errors.Count - 5} więcej");
        }

        StatusMessage = string.Join("\n", lines);
        HasResult = true;
    }
}