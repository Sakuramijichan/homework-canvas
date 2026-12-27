using System;
using SkiaSharp;
using Windows.UI;

namespace HomeworkCanvas.Controls;

public static class UiColors
{
    public static Color ToUi(SKColor color) => Color.FromArgb(color.Alpha, color.Red, color.Green, color.Blue);

    public static SKColor ToSk(Color color) => new(color.R, color.G, color.B, color.A);

    public static string ToHex(Color color) => $"#{color.R:X2}{color.G:X2}{color.B:X2}";

    public static Color Parse(string hex, Color fallback)
    {
        if (SKColor.TryParse(hex, out var color))
        {
            return ToUi(color);
        }

        return fallback;
    }

    public static Color WithAlpha(Color color, byte alpha) => Color.FromArgb(alpha, color.R, color.G, color.B);

    public static double Luminance(Color color)
    {
        static double Channel(byte v)
        {
            var s = v / 255.0;
            return s <= 0.04045 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4);
        }

        return 0.2126 * Channel(color.R) + 0.7152 * Channel(color.G) + 0.0722 * Channel(color.B);
    }
}
