using StudyFriend.ViewModels;

namespace StudyFriend.Drawables;

/// <summary>
/// 30-day activity bar chart - simple vertical bars colored by intensity.
/// </summary>
public class ActivityChartDrawable : IDrawable
{
    public List<DayActivity> Days { get; set; } = new();

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Days.Count == 0) return;

        var width = dirtyRect.Width;
        var height = dirtyRect.Height;
        var maxCount = Days.Max(d => d.Count);
        if (maxCount == 0) maxCount = 1;

        var barCount = Days.Count;
        var spacing = 2f;
        var totalSpacing = spacing * (barCount - 1);
        var barWidth = (width - totalSpacing) / barCount;

        for (int i = 0; i < Days.Count; i++)
        {
            var day = Days[i];
            var x = i * (barWidth + spacing);
            var ratio = (float)day.Count / maxCount;
            var barHeight = ratio * (height - 4);
            var y = height - barHeight;

            // Color intensity by ratio
            Color barColor;
            if (day.Count == 0)
                barColor = Color.FromArgb("#1A1F4E");      // empty - dark
            else if (ratio < 0.33f)
                barColor = Color.FromArgb("#4ECDC4");      // teal
            else if (ratio < 0.66f)
                barColor = Color.FromArgb("#4CC9F0");      // cyan
            else
                barColor = Color.FromArgb("#7209B7");      // purple - peak

            // Use FillPath workaround for the gradient bug
            var path = new PathF();
            path.AppendRoundedRectangle(x, y, barWidth, Math.Max(2, barHeight), 2);
            canvas.FillColor = barColor;
            canvas.FillPath(path);
        }
    }
}