using Egirsafe.Models;

namespace Egirsafe.Helpers;

public class WheelDrawable : IDrawable
{
    public IReadOnlyList<WheelPrize> Prizes { get; set; } = Array.Empty<WheelPrize>();

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Prizes.Count == 0) return;

        float w = dirtyRect.Width;
        float h = dirtyRect.Height;
        float cx = w / 2f;
        float cy = h / 2f;
        float r = MathF.Min(w, h) / 2f - 8f;

        int n = Prizes.Count;
        float sliceDeg = 360f / n;

        // Disardaki altin halka
        canvas.StrokeColor = Color.FromArgb("#FFD54F");
        canvas.StrokeSize = 8;
        canvas.DrawCircle(cx, cy, r + 2);

        canvas.StrokeColor = Color.FromArgb("#F57F17");
        canvas.StrokeSize = 2;
        canvas.DrawCircle(cx, cy, r + 6);

        // Dilimleri ciz — MAUI Graphics: 0 deg = 3 yonu, +deg = saat yonu tersi (CCW),
        // ekran Y ters oldugu icin 90 deg gorsel olarak TEPEDE. Slice 0'i tepeye koy ve
        // saat yonunde (clockwise=true) ilerle.
        for (int i = 0; i < n; i++)
        {
            var p = Prizes[i];
            float startAngle = 90f + sliceDeg / 2f - i * sliceDeg;
            float endAngle = startAngle - sliceDeg;

            canvas.FillColor = Color.FromArgb(p.ColorHex);
            canvas.FillArc(cx - r, cy - r, r * 2, r * 2, startAngle, endAngle, true);

            // Beyaz dilim ayraci
            canvas.StrokeColor = Colors.White;
            canvas.StrokeSize = 2;
            canvas.DrawArc(cx - r, cy - r, r * 2, r * 2, startAngle, endAngle, true, true);
        }

        // Etiketler ve ikonlar (her dilimin orta noktasi)
        for (int i = 0; i < n; i++)
        {
            var p = Prizes[i];
            // Tepeye gore saat yonunde, slice i'nin merkezi
            float midDegFromTop = (i + 0.5f) * sliceDeg;
            float rad = midDegFromTop * MathF.PI / 180f;
            float ix = cx + MathF.Sin(rad) * r * 0.62f;
            float iy = cy - MathF.Cos(rad) * r * 0.62f;

            canvas.SaveState();
            canvas.Translate(ix, iy);
            canvas.Rotate(midDegFromTop);

            canvas.FontColor = Colors.White;
            canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;

            float iconSize = MathF.Max(13, r * 0.10f);
            canvas.FontSize = iconSize;
            canvas.DrawString(p.Icon, 0, -r * 0.10f, HorizontalAlignment.Center);

            float labelSize = MathF.Max(9, r * 0.055f);
            canvas.FontSize = labelSize;
            canvas.DrawString(p.Title, 0, r * 0.05f, HorizontalAlignment.Center);

            canvas.RestoreState();
        }

        // Merkez gobek
        float hubR = r * 0.20f;
        canvas.FillColor = Colors.White;
        canvas.FillCircle(cx, cy, hubR);

        canvas.StrokeColor = Color.FromArgb("#F57F17");
        canvas.StrokeSize = 3;
        canvas.DrawCircle(cx, cy, hubR);

        canvas.FontColor = Color.FromArgb("#1B5E3F");
        canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
        canvas.FontSize = MathF.Max(13, r * 0.13f);
        canvas.DrawString("EGİR", cx, cy + r * 0.04f, HorizontalAlignment.Center);
    }
}
