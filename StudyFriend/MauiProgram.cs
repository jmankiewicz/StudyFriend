using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using StudyFriend.Services;

namespace StudyFriend;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // ── Services (singletons - shared state) ──
        builder.Services.AddSingleton<IDatabaseService, DatabaseService>();
        builder.Services.AddSingleton<ISpacedRepetitionService, SpacedRepetitionService>();
        builder.Services.AddSingleton<IImportService, ImportService>();
        // ── Services ──
        builder.Services.AddSingleton<IDatabaseService, DatabaseService>();
        builder.Services.AddSingleton<ISpacedRepetitionService, SpacedRepetitionService>();
        builder.Services.AddSingleton<IImportService, ImportService>();

        // ── ViewModels ──
        builder.Services.AddTransient<StudyFriend.ViewModels.DecksViewModel>();

        // ── Pages ──
        builder.Services.AddTransient<StudyFriend.Views.DecksPage>();
        // ── ViewModels ──
        builder.Services.AddTransient<StudyFriend.ViewModels.DecksViewModel>();
        builder.Services.AddTransient<StudyFriend.ViewModels.DeckDetailViewModel>();

        // ── Pages ──
        builder.Services.AddTransient<StudyFriend.Views.DecksPage>();
        builder.Services.AddTransient<StudyFriend.Views.DeckDetailPage>();

        // ── ViewModels ──
        builder.Services.AddTransient<StudyFriend.ViewModels.DecksViewModel>();
        builder.Services.AddTransient<StudyFriend.ViewModels.DeckDetailViewModel>();
        builder.Services.AddTransient<StudyFriend.ViewModels.ImportViewModel>();

        // ── Pages ──
        builder.Services.AddTransient<StudyFriend.Views.DecksPage>();
        builder.Services.AddTransient<StudyFriend.Views.DeckDetailPage>();
        builder.Services.AddTransient<StudyFriend.Views.ImportPage>();

        builder.Services.AddTransient<StudyFriend.ViewModels.StudyViewModel>();
        builder.Services.AddTransient<StudyFriend.Views.StudyPage>();

        builder.Services.AddTransient<StudyFriend.ViewModels.CosmicProgressViewModel>();
        builder.Services.AddTransient<StudyFriend.Views.CosmicProgressPage>();

        builder.Services.AddTransient<StudyFriend.ViewModels.StatsViewModel>();
        builder.Services.AddTransient<StudyFriend.Views.StatsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}