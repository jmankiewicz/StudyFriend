using StudyFriend.Models;

namespace StudyFriend.Services;

public interface ISpacedRepetitionService
{
    /// <summary>
    /// Apply user grade to a card, return updated card + cosmic km earned.
    /// </summary>
    (Flashcard updated, double kmEarned) ApplyGrade(Flashcard card, ReviewGrade grade);
}

/// <summary>
/// SM-2 with Anki-style adjustments:
/// - "Learning" steps for new cards (1m, 10m) before they enter review
/// - "Again" resets to relearning (10m), reduces ease, increments lapses
/// - "Hard" multiplies interval by 1.2 and lowers ease
/// - "Good" applies SM-2 formula: I(n) = I(n-1) * EF
/// - "Easy" multiplies more aggressively and bumps ease
/// </summary>
public class SpacedRepetitionService : ISpacedRepetitionService
{
    private const double MinEase = 1.3;
    private const double MaxEase = 2.5;

    // Learning steps (Anki defaults)
    private static readonly int[] LearningStepsMinutes = { 1, 10 };
    private const int RelearnStepMinutes = 10;
    private const int GraduatingIntervalDays = 1;
    private const int EasyIntervalDays = 4;

    // Cosmic km rewards per grade
    private const double KmAgain = 5;
    private const double KmHard = 20;
    private const double KmGood = 50;
    private const double KmEasy = 120;

    public (Flashcard updated, double kmEarned) ApplyGrade(Flashcard card, ReviewGrade grade)
    {
        var now = DateTime.UtcNow;
        double km;

        switch (card.State)
        {
            case CardState.New:
            case CardState.Learning:
                (card, km) = HandleLearning(card, grade, now);
                break;

            case CardState.Relearning:
                (card, km) = HandleRelearning(card, grade, now);
                break;

            case CardState.Review:
                (card, km) = HandleReview(card, grade, now);
                break;

            default:
                km = 0;
                break;
        }

        card.LastReviewedAt = now;
        return (card, km);
    }

    private (Flashcard, double) HandleLearning(Flashcard card, ReviewGrade grade, DateTime now)
    {
        switch (grade)
        {
            case ReviewGrade.Again:
                card.State = CardState.Learning;
                card.Repetitions = 0;
                card.DueDate = now.AddMinutes(LearningStepsMinutes[0]);
                return (card, KmAgain);

            case ReviewGrade.Hard:
                card.State = CardState.Learning;
                card.DueDate = now.AddMinutes(6);
                return (card, KmHard);

            case ReviewGrade.Good:
                var nextStep = card.Repetitions + 1;
                if (nextStep < LearningStepsMinutes.Length)
                {
                    card.Repetitions = nextStep;
                    card.State = CardState.Learning;
                    card.DueDate = now.AddMinutes(LearningStepsMinutes[nextStep]);
                }
                else
                {
                    // Graduate to review
                    card.State = CardState.Review;
                    card.Interval = GraduatingIntervalDays;
                    card.Repetitions = 1;
                    card.DueDate = now.AddDays(card.Interval);
                }
                return (card, KmGood);

            case ReviewGrade.Easy:
                card.State = CardState.Review;
                card.Interval = EasyIntervalDays;
                card.Repetitions = 1;
                card.EaseFactor = Math.Min(MaxEase, card.EaseFactor + 0.15);
                card.DueDate = now.AddDays(card.Interval);
                return (card, KmEasy);
        }
        return (card, 0);
    }

    private (Flashcard, double) HandleRelearning(Flashcard card, ReviewGrade grade, DateTime now)
    {
        if (grade == ReviewGrade.Again)
        {
            card.DueDate = now.AddMinutes(RelearnStepMinutes);
            return (card, KmAgain);
        }

        // Hard / Good / Easy → back to review with reduced interval
        var newInterval = Math.Max(1, (int)Math.Round(card.Interval * 0.5));
        card.State = CardState.Review;
        card.Interval = newInterval;
        card.DueDate = now.AddDays(newInterval);

        var km = grade switch
        {
            ReviewGrade.Hard => KmHard,
            ReviewGrade.Good => KmGood,
            ReviewGrade.Easy => KmEasy,
            _ => 0
        };
        if (grade == ReviewGrade.Easy) card.EaseFactor = Math.Min(MaxEase, card.EaseFactor + 0.15);
        return (card, km);
    }

    private (Flashcard, double) HandleReview(Flashcard card, ReviewGrade grade, DateTime now)
    {
        switch (grade)
        {
            case ReviewGrade.Again:
                card.Lapses++;
                card.Repetitions = 0;
                card.EaseFactor = Math.Max(MinEase, card.EaseFactor - 0.20);
                card.State = CardState.Relearning;
                card.DueDate = now.AddMinutes(RelearnStepMinutes);
                return (card, KmAgain);

            case ReviewGrade.Hard:
                card.EaseFactor = Math.Max(MinEase, card.EaseFactor - 0.15);
                card.Interval = Math.Max(1, (int)Math.Round(card.Interval * 1.2));
                card.Repetitions++;
                card.DueDate = now.AddDays(card.Interval);
                return (card, KmHard + Math.Min(50, card.Interval * 1.0));

            case ReviewGrade.Good:
                card.Interval = card.Repetitions == 0
                    ? GraduatingIntervalDays
                    : Math.Max(1, (int)Math.Round(card.Interval * card.EaseFactor));
                card.Repetitions++;
                card.DueDate = now.AddDays(card.Interval);
                return (card, KmGood + Math.Min(150, card.Interval * 2.0));

            case ReviewGrade.Easy:
                card.EaseFactor = Math.Min(MaxEase, card.EaseFactor + 0.15);
                card.Interval = Math.Max(1, (int)Math.Round(card.Interval * card.EaseFactor * 1.3));
                card.Repetitions++;
                card.DueDate = now.AddDays(card.Interval);
                return (card, KmEasy + Math.Min(300, card.Interval * 3.0));
        }
        return (card, 0);
    }
}