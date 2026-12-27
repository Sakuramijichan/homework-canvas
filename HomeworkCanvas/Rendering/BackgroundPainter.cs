using System;
using System.Runtime.InteropServices;
using HomeworkCanvas.Models;
using SkiaSharp;

namespace HomeworkCanvas.Rendering;

public static class BackgroundPainter
{
    public const int DesignWidth = 3840;
    public const int DesignHeight = 2160;

    private static SKBitmap? _noise;

    public static void Paint(SKCanvas canvas, BackgroundSpec spec, SKColor accent, bool attachmentPage = false)
    {
        var rect = new SKRect(0, 0, DesignWidth, DesignHeight);
        var c1 = ColorUtil.Parse(spec.Color1, new SKColor(11, 18, 32));
        var c2 = ColorUtil.Parse(spec.Color2, new SKColor(22, 50, 74));
        var mode = (spec.Mode ?? "glass").ToLowerInvariant();
        var isLight = ColorUtil.IsLight(ColorUtil.Mix(c1, c2, 0.5f));

        canvas.Save();
        canvas.ClipRect(rect);

        switch (mode)
        {
            case "solid":
                using (var paint = new SKPaint { Color = c1, IsAntialias = true })
                {
                    canvas.DrawRect(rect, paint);
                }
                AddSoftGlow(canvas, new SKPoint(3260, 220), 1100, ColorUtil.WithAlpha(ColorUtil.Lighten(c1, 0.35f), isLight ? 90 : 45));
                AddSoftGlow(canvas, new SKPoint(560, 1960), 1050, ColorUtil.WithAlpha(accent, 24));
                break;

            case "gradient":
                DrawGradientBase(canvas, rect, c1, c2, spec.Angle);
                AddSoftGlow(canvas, new SKPoint(3300, 180), 1200, ColorUtil.WithAlpha(accent, 34));
                AddSoftGlow(canvas, new SKPoint(420, 2070), 1100, ColorUtil.WithAlpha(ColorUtil.Lighten(c2, 0.3f), 34));
                break;

            case "acrylic":
                DrawGradientBase(canvas, rect, c1, c2, spec.Angle);
                DrawAcrylic(canvas, isLight, accent, c2);
                break;

            case "glass":
            default:
                DrawGradientBase(canvas, rect, c1, c2, spec.Angle);
                DrawGlass(canvas, isLight, accent, c2);
                break;
        }

        if (mode is "glass" or "acrylic")
        {
            DrawGrain(canvas, isLight, mode == "acrylic" ? 26 : 14);
        }

        DrawVignette(canvas, rect, isLight);

        canvas.Restore();
    }

    private static void DrawGradientBase(SKCanvas canvas, SKRect rect, SKColor c1, SKColor c2, int angle)
    {
        var dir = AngleVector(angle);
        var center = new SKPoint(rect.MidX, rect.MidY);
        var length = (float)Math.Sqrt(rect.Width * rect.Width + rect.Height * rect.Height) * 0.62f;
        var start = new SKPoint(center.X - dir.X * length * 0.5f, center.Y - dir.Y * length * 0.5f);
        var end = new SKPoint(center.X + dir.X * length * 0.5f, center.Y + dir.Y * length * 0.5f);

        using var shader = SKShader.CreateLinearGradient(
            start,
            end,
            new[] { c1, ColorUtil.Mix(c1, c2, 0.55f), c2 },
            new[] { 0f, 0.58f, 1f },
            SKShaderTileMode.Clamp);
        using var paint = new SKPaint { Shader = shader };
        canvas.DrawRect(rect, paint);
    }

    private static void DrawGlass(SKCanvas canvas, bool isLight, SKColor accent, SKColor baseColor)
    {
        AddSoftGlow(canvas, new SKPoint(3040, 300), 950, ColorUtil.WithAlpha(ColorUtil.Lighten(baseColor, 0.42f), isLight ? 80 : 95));
        AddSoftGlow(canvas, new SKPoint(850, 1820), 1050, ColorUtil.WithAlpha(accent, isLight ? 26 : 52));
        AddSoftGlow(canvas, new SKPoint(360, 280), 720, ColorUtil.WithAlpha(new SKColor(236, 72, 153), isLight ? 20 : 30));

        // Thin diagonal light streaks.
        canvas.Save();
        canvas.RotateDegrees(-26, 1920, 1080);
        for (var i = 0; i < 3; i++)
        {
            var x = 1080 + i * 760;
            var alpha = isLight ? 18 : 12;
            using var paint = new SKPaint
            {
                Color = new SKColor(255, 255, 255, (byte)alpha),
                IsAntialias = true,
                MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 26),
            };
            canvas.DrawRoundRect(new SKRect(x, -700, x + 150 + i * 60, 2900), 80, 80, paint);
        }
        canvas.Restore();

        // A barely-there glass ring.
        using var ring = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 2,
            Color = new SKColor(255, 255, 255, isLight ? (byte)38 : (byte)24),
        };
        canvas.DrawCircle(3440, 1830, 430, ring);
        canvas.DrawCircle(3440, 1830, 500, ring);
    }

    private static void DrawAcrylic(SKCanvas canvas, bool isLight, SKColor accent, SKColor baseColor)
    {
        AddSoftGlow(canvas, new SKPoint(3100, 360), 1150, ColorUtil.WithAlpha(ColorUtil.Lighten(baseColor, 0.5f), isLight ? 100 : 88));
        AddSoftGlow(canvas, new SKPoint(720, 1780), 1150, ColorUtil.WithAlpha(accent, isLight ? 32 : 60));

        using (var wash = new SKPaint
               {
                   Color = isLight ? new SKColor(255, 255, 255, 72) : new SKColor(255, 255, 255, 18),
                   IsAntialias = true,
               })
        {
            canvas.DrawRect(new SKRect(0, 0, DesignWidth, DesignHeight), wash);
        }

        using var dotPaint = new SKPaint
        {
            IsAntialias = true,
            Color = isLight ? new SKColor(30, 41, 59, 16) : new SKColor(255, 255, 255, 12),
        };
        for (var y = 90; y < DesignHeight; y += 56)
        {
            for (var x = 90; x < DesignWidth; x += 56)
            {
                canvas.DrawCircle(x, y, 1.7f, dotPaint);
            }
        }
    }

    private static void AddSoftGlow(SKCanvas canvas, SKPoint center, float radius, SKColor color)
    {
        if (color.Alpha == 0)
        {
            return;
        }

        using var shader = SKShader.CreateRadialGradient(
            center,
            radius,
            new[] { color, ColorUtil.WithAlpha(color, 0) },
            new[] { 0f, 1f },
            SKShaderTileMode.Clamp);
        using var paint = new SKPaint { Shader = shader, IsAntialias = true };
        canvas.DrawCircle(center, radius, paint);
    }

    private static void DrawGrain(SKCanvas canvas, bool isLight, int alpha)
    {
        _noise ??= CreateNoise();
        using var shader = SKShader.CreateBitmap(_noise, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
        using var paint = new SKPaint
        {
            Shader = shader,
            BlendMode = isLight ? SKBlendMode.Multiply : SKBlendMode.SoftLight,
            Color = new SKColor(255, 255, 255, (byte)Math.Clamp(alpha, 0, 255)),
            IsAntialias = false,
        };
        canvas.DrawRect(new SKRect(0, 0, DesignWidth, DesignHeight), paint);
    }

    private static void DrawVignette(SKCanvas canvas, SKRect rect, bool isLight)
    {
        var center = new SKPoint(rect.MidX, rect.MidY);
        var color = isLight ? new SKColor(53, 38, 25, 48) : new SKColor(0, 0, 0, 108);
        using var shader = SKShader.CreateRadialGradient(
            center,
            rect.Width * 0.72f,
            new[] { new SKColor(0, 0, 0, 0), new SKColor(0, 0, 0, 0), color },
            new[] { 0f, 0.55f, 1f },
            SKShaderTileMode.Clamp);
        using var paint = new SKPaint { Shader = shader };
        canvas.DrawRect(rect, paint);
    }

    private static SKBitmap CreateNoise()
    {
        const int size = 384;
        var bitmap = new SKBitmap(new SKImageInfo(size, size, SKColorType.Bgra8888, SKAlphaType.Premul));
        var bytes = new byte[size * size * 4];
        var random = new Random(20261205);
        for (var i = 0; i < size * size; i++)
        {
            var v = (byte)random.Next(70, 190);
            var offset = i * 4;
            bytes[offset] = v;
            bytes[offset + 1] = v;
            bytes[offset + 2] = v;
            bytes[offset + 3] = 255;
        }

        var pixels = bitmap.GetPixels();
        Marshal.Copy(bytes, 0, pixels, bytes.Length);
        bitmap.NotifyPixelsChanged();
        return bitmap;
    }

    private static SKPoint AngleVector(int angle)
    {
        var rad = angle * Math.PI / 180.0;
        return new SKPoint((float)Math.Cos(rad), (float)Math.Sin(rad));
    }
}
