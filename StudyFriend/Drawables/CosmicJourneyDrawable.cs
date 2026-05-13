using StudyFriend.Models;

namespace StudyFriend.Drawables;

/// <summary>
/// Renders the cosmic journey: starfield, trajectory line, milestones, and the rocket.
/// Position of rocket is determined by `TotalKilometers`.
/// </summary>
public class CosmicJourneyDrawable : IDrawable
{
    public double TotalKilometers { get; set; }

    private static readonly (float x, float y, float size, float alpha)[] Stars = GenerateStars(120);

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var width = dirtyRect.Width;
        var height = dirtyRect.Height;

        // ── 1. Background gradient ──
        var bgPaint = new LinearGradientPaint
        {
            StartColor = Color.FromArgb("#050818"),
            EndColor = Color.FromArgb("#1A1F4E"),
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 1)
        };
        canvas.SetFillPaint(bgPaint, dirtyRect);
        canvas.FillRectangle(dirtyRect);

        // ── 2. Stars (also as emoji-text "·") ──
        foreach (var (sx, sy, _, alpha) in Stars)
        {
            canvas.FontColor = Color.FromRgba(255, 255, 255, alpha);
            canvas.FontSize = 6;
            canvas.DrawString("·", sx * width, sy * height, HorizontalAlignment.Center);
        }

        // ── 3. Trajectory ──
        var startX = width * 0.12f;
        var startY = height * 0.78f;
        var endX = width * 0.88f;
        var endY = height * 0.22f;

        var path = new PathF();
        path.MoveTo(startX, startY);
        var ctrl1X = width * 0.35f;
        var ctrl1Y = height * 0.85f;
        var ctrl2X = width * 0.65f;
        var ctrl2Y = height * 0.15f;
        path.CurveTo(ctrl1X, ctrl1Y, ctrl2X, ctrl2Y, endX, endY);

        canvas.StrokeColor = Color.FromArgb("#5C6BAA");
        canvas.StrokeSize = 1.5f;
        canvas.StrokeDashPattern = new float[] { 4, 6 };
        canvas.DrawPath(path);
        canvas.StrokeDashPattern = null;

        // ── 4. Milestone markers as EMOJI ──
        var milestones = CosmicMilestones.All;
        var nonZeroMilestones = milestones.Where(m => m.DistanceKm > 0).ToList();

        const float emojiBox = 32f;
        const float emojiSize = 22f;

        for (int i = 0; i < nonZeroMilestones.Count; i++)
        {
            var m = nonZeroMilestones[i];
            var t = (i + 1) / (float)nonZeroMilestones.Count;
            var (mx, my) = BezierPoint(startX, startY, ctrl1X, ctrl1Y, ctrl2X, ctrl2Y, endX, endY, t);

            var reached = TotalKilometers >= m.DistanceKm;

            // Reached: full emoji + small "checkmark dot" beneath. Unreached: faded emoji.
            canvas.FontSize = emojiSize;
            canvas.FontColor = reached
                ? Colors.White
                : Color.FromRgba(255, 255, 255, 0.25f); // dim unreached

            canvas.DrawString(
                m.Emoji,
                mx - emojiBox / 2, my - emojiBox / 2, emojiBox, emojiBox,
                HorizontalAlignment.Center,
                VerticalAlignment.Center);

            // Tiny checkmark indicator below reached milestones
            if (reached)
            {
                canvas.FontSize = 9;
                canvas.FontColor = Color.FromArgb("#06D6A0");
                canvas.DrawString("✓",
                    mx - 8, my + emojiBox / 2 - 2, 16, 12,
                    HorizontalAlignment.Center,
                    VerticalAlignment.Center);
            }
        }

        // ── 5. The rocket ──
        var progress = ComputeRocketT(TotalKilometers, milestones);
        var (rx, ry) = BezierPoint(startX, startY, ctrl1X, ctrl1Y, ctrl2X, ctrl2Y, endX, endY, progress);

        var (rx2, ry2) = BezierPoint(startX, startY, ctrl1X, ctrl1Y, ctrl2X, ctrl2Y, endX, endY, Math.Min(1f, progress + 0.01f));
        var angle = Math.Atan2(ry2 - ry, rx2 - rx);

        DrawRocket(canvas, rx, ry, (float)angle);

        // ── 6. Distance label ──
        canvas.FontSize = 13;
        canvas.FontColor = Color.FromArgb("#4CC9F0");
        var distanceText = $"{TotalKilometers:N0} km";
        canvas.DrawString(distanceText, rx + 24, ry + 4, HorizontalAlignment.Left);
    }

    private void DrawRocket(ICanvas canvas, float cx, float cy, float angle)
    {
        canvas.SaveState();
        canvas.Translate(cx, cy);

        canvas.Rotate(angle * 180f / (float)Math.PI + 45);
        canvas.FontSize = 32;
        canvas.FontColor = Colors.White;

        const float box = 44f;
        canvas.DrawString("🚀", -box / 2, -box / 2, box, box,
            HorizontalAlignment.Center,
            VerticalAlignment.Center);

        canvas.RestoreState();
    }

    private static float ComputeRocketT(double totalKm, List<CosmicMilestone> milestones)
    {
        var nonZero = milestones.Where(m => m.DistanceKm > 0).ToList();
        if (nonZero.Count == 0) return 0f;

        if (totalKm < nonZero[0].DistanceKm)
        {
            var slotEnd = 1f / nonZero.Count;
            var ratio = (float)(totalKm / nonZero[0].DistanceKm);
            return slotEnd * ratio;
        }

        for (int i = 0; i < nonZero.Count - 1; i++)
        {
            var lo = nonZero[i];
            var hi = nonZero[i + 1];
            if (totalKm >= lo.DistanceKm && totalKm < hi.DistanceKm)
            {
                var slotLo = (i + 1) / (float)nonZero.Count;
                var slotHi = (i + 2) / (float)nonZero.Count;
                var ratio = (float)((totalKm - lo.DistanceKm) / (hi.DistanceKm - lo.DistanceKm));
                return slotLo + (slotHi - slotLo) * ratio;
            }
        }

        return 1f;
    }

    private static (float x, float y) BezierPoint(
        float p0x, float p0y, float p1x, float p1y,
        float p2x, float p2y, float p3x, float p3y, float t)
    {
        var u = 1 - t;
        var tt = t * t;
        var uu = u * u;
        var uuu = uu * u;
        var ttt = tt * t;

        var x = uuu * p0x + 3 * uu * t * p1x + 3 * u * tt * p2x + ttt * p3x;
        var y = uuu * p0y + 3 * uu * t * p1y + 3 * u * tt * p2y + ttt * p3y;
        return (x, y);
    }

    private static (float x, float y, float size, float alpha)[] GenerateStars(int count)
    {
        var rng = new Random(42);
        var stars = new (float, float, float, float)[count];
        for (int i = 0; i < count; i++)
        {
            stars[i] = (
                (float)rng.NextDouble(),
                (float)rng.NextDouble(),
                1.0f + (float)rng.NextDouble() * 2.5f,
                0.5f + (float)rng.NextDouble() * 0.5f
            );
        }
        return stars;
    }
}