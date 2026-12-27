using System;
using System.Globalization;
using SkiaSharp;

namespace HomeworkCanvas.Rendering;

public static class ColorUtil
{
    public static SKColor Parse(string? hex, SKColor fallback)
    {
        if (string.IsNullOrWhiteSpace(hex))
        {
            return fallback;
        }

        var text = hex.Trim();
        if (!text.StartsWith('#'))
        {
            text = "#" + text;
        }

        if (SKColor.TryParse(text, out var color))
        {
            return color;
        }

        return fallback;
    }

    public static string ToHex(SKColor color) =>
        $"#{color.Red:X2}{color.Green:X2}{color.Blue:X2}";

    public static SKColor WithAlpha(SKColor color, int alpha) =>
        new(color.Red, color.Green, color.Blue, (byte)Math.Clamp(alpha, 0, 255));

    public static SKColor Lighten(SKColor c, float amount)
    {
        amount = Math.Clamp(amount, 0f, 1f);
        return new SKColor(
            (byte)(c.Red + (255 - c.Red) * amount),
            (byte)(c.Green + (255 - c.Green) * amount),
            (byte)(c.Blue + (255 - c.Blue) * amount),
            c.Alpha);
    }

    public static SKColor Darken(SKColor c, float amount)
    {
        amount = Math.Clamp(amount, 0f, 1f);
        return new SKColor(
            (byte)(c.Red * (1 - amount)),
            (byte)(c.Green * (1 - amount)),
            (byte)(c.Blue * (1 - amount)),
            c.Alpha);
    }

    public static SKColor Mix(SKColor a, SKColor b, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return new SKColor(
            (byte)(a.Red + (b.Red - a.Red) * t),
            (byte)(a.Green + (b.Green - a.Green) * t),
            (byte)(a.Blue + (b.Blue - a.Blue) * t),
            (byte)(a.Alpha + (b.Alpha - a.Alpha) * t));
    }

    public static double Luminance(SKColor color)
    {
        static double Channel(byte v)
        {
            var s = v / 255.0;
            return s <= 0.04045 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4);
        }

        return 0.2126 * Channel(color.Red) + 0.7152 * Channel(color.Green) + 0.0722 * Channel(color.Blue);
    }

    public static bool IsLight(SKColor color) => Luminance(color) > 0.58;

    /// <summary>
    /// A vivid accent for the numbered badge inside a coloured card. It shifts the
    /// card hue to its complement so the number stays clearly separate from the
    /// detail text while remaining colourful.
    /// </summary>
    public static SKColor NumberAccent(SKColor background)
    {
        var (hue, saturation, _) = ToHsl(background);
        var luminance = Luminance(background);

        if (saturation < 0.12)
        {
            return luminance > 0.55
                ? new SKColor(37, 99, 235)
                : new SKColor(250, 204, 21);
        }

        var complement = (hue + 145f) % 360f;
        return luminance > 0.52
            ? FromHsl(complement, 0.82f, 0.31f)
            : FromHsl(complement, 0.88f, 0.75f);
    }

    public static (float Hue, float Saturation, float Lightness) ToHsl(SKColor color)
    {
        var r = color.Red / 255f;
        var g = color.Green / 255f;
        var b = color.Blue / 255f;
        var max = Math.Max(r, Math.Max(g, b));
        var min = Math.Min(r, Math.Min(g, b));
        var l = (max + min) / 2f;
        if (Math.Abs(max - min) < 0.0001f)
        {
            return (0, 0, l);
        }

        var d = max - min;
        var s = l > 0.5f ? d / (2f - max - min) : d / (max + min);
        float h;
        if (Math.Abs(max - r) < 0.0001f)
        {
            h = ((g - b) / d + (g < b ? 6f : 0f)) / 6f;
        }
        else if (Math.Abs(max - g) < 0.0001f)
        {
            h = ((b - r) / d + 2f) / 6f;
        }
        else
        {
            h = ((r - g) / d + 4f) / 6f;
        }

        return (h * 360f, s, l);
    }

    public static SKColor FromHsl(float hue, float saturation, float lightness)
    {
        hue = ((hue % 360f) + 360f) % 360f;
        saturation = Math.Clamp(saturation, 0f, 1f);
        lightness = Math.Clamp(lightness, 0f, 1f);

        if (saturation <= 0.0001f)
        {
            var v = (byte)Math.Round(lightness * 255f);
            return new SKColor(v, v, v);
        }

        var q = lightness < 0.5f
            ? lightness * (1 + saturation)
            : lightness + saturation - lightness * saturation;
        var p = 2 * lightness - q;
        var hk = hue / 360f;

        static float Channel(float p, float q, float t)
        {
            if (t < 0) t += 1;
            if (t > 1) t -= 1;
            if (t < 1f / 6f) return p + (q - p) * 6 * t;
            if (t < 1f / 2f) return q;
            if (t < 2f / 3f) return p + (q - p) * (2f / 3f - t) * 6;
            return p;
        }

        return new SKColor(
            (byte)Math.Round(Channel(p, q, hk + 1f / 3f) * 255f),
            (byte)Math.Round(Channel(p, q, hk) * 255f),
            (byte)Math.Round(Channel(p, q, hk - 1f / 3f) * 255f));
    }

    /// <summary>Readable foreground for a filled card.</summary>
    public static SKColor ContrastText(SKColor background)
    {
        var lum = Luminance(background);
        if (lum > 0.62)
        {
            return new SKColor(17, 24, 39);
        }

        if (lum > 0.42)
        {
            return new SKColor(8, 15, 30);
        }

        return SKColors.White;
    }

    public static string FormatDate(DateTime date)
    {
        var week = date.DayOfWeek switch
        {
            DayOfWeek.Monday => "周一",
            DayOfWeek.Tuesday => "周二",
            DayOfWeek.Wednesday => "周三",
            DayOfWeek.Thursday => "周四",
            DayOfWeek.Friday => "周五",
            DayOfWeek.Saturday => "周六",
            _ => "周日",
        };
        return $"{date:yyyy.MM.dd}  {week}";
    }

    public static string FormatPeriod(DateTime start, DateTime end)
    {
        if (end < start)
        {
            (start, end) = (end, start);
        }

        if (start.Year == end.Year)
        {
            if (start.Month == end.Month)
            {
                return start.Year == DateTime.Today.Year
                    ? $"{start:MM.dd} — {end:MM.dd}"
                    : $"{start:yyyy.MM.dd} — {end:MM.dd}";
            }

            return $"{start:yyyy.MM.dd} — {end:MM.dd}";
        }

        return $"{start:yyyy.MM.dd} — {end:yyyy.MM.dd}";
    }

    public static string NumberToChinese(int number)
    {
        if (number <= 0)
        {
            return number.ToString(CultureInfo.InvariantCulture);
        }

        string[] digits = { "零", "一", "二", "三", "四", "五", "六", "七", "八", "九" };
        if (number < 10)
        {
            return digits[number];
        }

        if (number < 20)
        {
            return "十" + (number % 10 == 0 ? "" : digits[number % 10]);
        }

        if (number < 100)
        {
            var tens = digits[number / 10] + "十";
            return number % 10 == 0 ? tens : tens + digits[number % 10];
        }

        return number.ToString(CultureInfo.InvariantCulture);
    }
}
