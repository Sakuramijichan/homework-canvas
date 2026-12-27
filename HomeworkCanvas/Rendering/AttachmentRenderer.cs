using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HomeworkCanvas.Models;
using HomeworkCanvas.Services;
using SkiaSharp;

namespace HomeworkCanvas.Rendering;

public static class AttachmentRenderer
{
    private const float PanelLeft = 200;
    private const float PanelTop = 458;
    private const float PanelRight = 3640;
    private const float PanelBottom = 2032;
    private const float ContentLeft = 264;
    private const float ContentTop = 524;
    private const float ContentRight = 3576;
    private const float ContentBottom = 1968;
    private const float ContentWidth = ContentRight - ContentLeft;
    private const float ContentHeight = ContentBottom - ContentTop;

    public static byte[] RenderPng(BoardDocument board, int width = 3840, int quality = 96)
    {
        var scale = width / (float)BackgroundPainter.DesignWidth;
        var height = (int)Math.Round(BackgroundPainter.DesignHeight * scale);
        using var surface = SKSurface.Create(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul));
        var canvas = surface.Canvas;
        canvas.Clear(SKColors.Black);
        canvas.Scale(scale);
        Draw(canvas, board);
        canvas.Flush();
        using var image = surface.Snapshot();
        using var data = image.Encode(SKEncodedImageFormat.Png, quality);
        return data.ToArray();
    }

    public static void Draw(SKCanvas canvas, BoardDocument board)
    {
        board.Normalize();
        var accent = ColorUtil.Parse(board.DetailColor, new SKColor(34, 211, 238));
        BackgroundPainter.Paint(canvas, board.Background, accent, attachmentPage: true);

        var c1 = ColorUtil.Parse(board.Background.Color1, new SKColor(11, 18, 32));
        var c2 = ColorUtil.Parse(board.Background.Color2, new SKColor(22, 50, 74));
        var isLight = ColorUtil.IsLight(ColorUtil.Mix(c1, c2, 0.5f));
        var muted = isLight ? new SKColor(30, 41, 59, 165) : new SKColor(255, 255, 255, 168);
        var faint = isLight ? new SKColor(15, 23, 42, 26) : new SKColor(255, 255, 255, 28);
        var typeface = FontProvider.Resolve(board, SKFontStyle.Bold);

        DrawHeader(canvas, board, isLight, muted, accent, typeface);

        var loaded = new List<(AttachmentItem Item, SKBitmap Bitmap)>();
        foreach (var attachment in board.Attachments)
        {
            if (string.IsNullOrWhiteSpace(attachment.StoredPath) || !File.Exists(attachment.StoredPath))
            {
                continue;
            }

            try
            {
                loaded.Add((attachment, ImageLoader.Load(attachment.StoredPath, 3000)));
            }
            catch
            {
                // A broken attachment should not prevent the rest of the page rendering.
            }
        }

        if (loaded.Count == 0)
        {
            DrawEmptyState(canvas, isLight, muted, accent, typeface);
            DrawFooter(canvas, isLight, muted, faint, typeface);
            return;
        }

        DrawImages(canvas, loaded, isLight);

        foreach (var (_, bitmap) in loaded)
        {
            bitmap.Dispose();
        }

        DrawFooter(canvas, isLight, muted, faint, typeface);
    }

    private static void DrawHeader(SKCanvas canvas, BoardDocument board, bool isLight, SKColor muted, SKColor accent, SKTypeface typeface)
    {
        using (var ring = new SKPaint
               {
                   IsAntialias = true,
                   Style = SKPaintStyle.Stroke,
                   StrokeWidth = 2,
                   Color = isLight ? new SKColor(15, 23, 42, 24) : new SKColor(255, 255, 255, 26),
               })
        {
            canvas.DrawCircle(3470, 210, 330, ring);
            canvas.DrawCircle(3470, 210, 410, ring);
        }

        using var smallFont = new SKFont(typeface, 30) { Subpixel = true, Edging = SKFontEdging.SubpixelAntialias };
        using var eyebrowPaint = new SKPaint { Color = accent, IsAntialias = true };
        using var barPaint = new SKPaint { Color = accent, IsAntialias = true };
        canvas.DrawRect(new SKRect(220, 122, 286, 129), barPaint);
        canvas.DrawText(Localization.Translate("WEEKLY HOMEWORK  ·  附件"), 306, 148, smallFont, eyebrowPaint);

        var title = Localization.T("附件");
        var titleColor = ColorUtil.Parse(board.TitleColor, SKColors.White);
        using var titleFont = new SKFont(typeface, 156) { Subpixel = true, Edging = SKFontEdging.SubpixelAntialias };
        using var titlePaint = new SKPaint { Color = titleColor, IsAntialias = true };
        canvas.DrawText(title, 218, 342, titleFont, titlePaint);

        var count = board.Attachments.Count;
        var summary = count == 0 ? "暂无附件" : $"共 {count} 张附件  ·  已按原图比例优化排布";
        summary = Localization.Translate(summary);
        using var summaryFont = new SKFont(typeface, 33) { Subpixel = true, Edging = SKFontEdging.SubpixelAntialias };
        using var summaryPaint = new SKPaint { Color = muted, IsAntialias = true };
        canvas.DrawText(summary, 222, 404, summaryFont, summaryPaint);

        var period = ColorUtil.FormatPeriod(board.PeriodStart, board.PeriodEnd);
        using var dateFont = new SKFont(typeface, 33) { Subpixel = true, Edging = SKFontEdging.SubpixelAntialias };
        using var datePaint = new SKPaint { Color = muted, IsAntialias = true, TextAlign = SKTextAlign.Right };
        canvas.DrawText(period, 3620, 342, dateFont, datePaint);

        using var lineShader = SKShader.CreateLinearGradient(
            new SKPoint(220, 0),
            new SKPoint(3620, 0),
            new[] { ColorUtil.WithAlpha(accent, 150), ColorUtil.WithAlpha(accent, 20), new SKColor(0, 0, 0, 0) },
            new[] { 0f, 0.5f, 1f },
            SKShaderTileMode.Clamp);
        using var linePaint = new SKPaint { Shader = lineShader, IsAntialias = true };
        canvas.DrawRect(new SKRect(220, 442, 3620, 444), linePaint);
    }

    private static void DrawImages(SKCanvas canvas, List<(AttachmentItem Item, SKBitmap Bitmap)> images, bool isLight)
    {
        var aspects = images.Select(i => Math.Max(0.08, (double)i.Bitmap.Width / Math.Max(1, i.Bitmap.Height))).ToList();
        var rows = PlanRows(aspects, ContentWidth, ContentHeight, 26);

        var totalHeight = rows.Sum(r => r.Height) + 26 * Math.Max(0, rows.Count - 1);
        var offsetY = Math.Max(0, (ContentHeight - totalHeight) / 2f);
        var blockTop = ContentTop + offsetY;

        using (var panelPaint = new SKPaint
               {
                   IsAntialias = true,
                   Color = isLight ? new SKColor(255, 255, 255, 76) : new SKColor(255, 255, 255, 14),
               })
        using (var panelBorder = new SKPaint
               {
                   IsAntialias = true,
                   Style = SKPaintStyle.Stroke,
                   StrokeWidth = 2,
                   Color = isLight ? new SKColor(30, 41, 59, 22) : new SKColor(255, 255, 255, 26),
               })
        {
            var panelRect = new SKRect(
                ContentLeft - 34,
                blockTop - 34,
                ContentRight + 34,
                blockTop + totalHeight + 34);
            canvas.DrawRoundRect(panelRect, 38, 38, panelPaint);
            canvas.DrawRoundRect(panelRect, 38, 38, panelBorder);
        }

        var y = blockTop;

        foreach (var row in rows)
        {
            var rowTotalWidth = 0f;
            for (var i = row.Start; i < row.End; i++)
            {
                rowTotalWidth += (float)(row.Height * aspects[i]);
            }

            rowTotalWidth += 26 * (row.End - row.Start - 1);
            var x = ContentLeft + Math.Max(0, (ContentWidth - rowTotalWidth) / 2f);

            for (var i = row.Start; i < row.End; i++)
            {
                var image = images[i];
                var w = (float)(row.Height * aspects[i]);
                var rect = new SKRect(x, y, x + w, y + row.Height);
                DrawImage(canvas, image.Bitmap, rect, isLight);
                x += w + 26;
            }

            y += row.Height + 26;
        }
    }

    private sealed record RowPlan(int Start, int End, float Height);

    private static List<RowPlan> PlanRows(List<double> aspects, float width, float height, float gap)
    {
        var n = aspects.Count;
        if (n == 0)
        {
            return new List<RowPlan>();
        }

        var prefix = new double[n + 1];
        for (var i = 0; i < n; i++)
        {
            prefix[i + 1] = prefix[i] + aspects[i];
        }

        var dp = new float[n + 1, n + 1];
        var parent = new int[n + 1, n + 1];
        for (var r = 0; r <= n; r++)
        {
            for (var i = 0; i <= n; i++)
            {
                dp[r, i] = float.PositiveInfinity;
                parent[r, i] = -1;
            }
        }

        dp[0, 0] = 0;

        for (var r = 1; r <= n; r++)
        {
            for (var i = r; i <= n; i++)
            {
                for (var k = r - 1; k < i; k++)
                {
                    if (float.IsInfinity(dp[r - 1, k]))
                    {
                        continue;
                    }

                    var count = i - k;
                    var sum = prefix[i] - prefix[k];
                    var rowHeight = (width - gap * (count - 1)) / (float)sum;
                    var candidate = dp[r - 1, k] + rowHeight + (r > 1 ? gap : 0);
                    if (candidate < dp[r, i])
                    {
                        dp[r, i] = candidate;
                        parent[r, i] = k;
                    }
                }
            }
        }

        var bestRows = 1;
        var bestHeight = -1f;
        for (var r = 1; r <= n; r++)
        {
            if (dp[r, n] <= height + 0.5f && dp[r, n] > bestHeight)
            {
                bestHeight = dp[r, n];
                bestRows = r;
            }
        }

        if (bestHeight < 0)
        {
            // Not enough vertical room: fit everything into a single row at content height.
            var rowHeight = height;
            var totalWidth = aspects.Sum(a => rowHeight * a) + gap * (n - 1);
            if (totalWidth > width)
            {
                rowHeight = (width - gap * (n - 1)) / (float)aspects.Sum();
            }

            return new List<RowPlan> { new(0, n, Math.Max(40, rowHeight)) };
        }

        var result = new List<RowPlan>();
        var idx = n;
        for (var r = bestRows; r >= 1; r--)
        {
            var start = parent[r, idx];
            if (start < 0)
            {
                start = 0;
            }

            var count = idx - start;
            var sum = prefix[idx] - prefix[start];
            var rowHeight = (width - gap * (count - 1)) / (float)sum;
            result.Insert(0, new RowPlan(start, idx, rowHeight));
            idx = start;
        }

        return result;
    }

    private static void DrawImage(SKCanvas canvas, SKBitmap bitmap, SKRect rect, bool isLight)
    {
        var radius = Math.Min(32, rect.Height * 0.08f);
        using (var shadowFilter = SKImageFilter.CreateDropShadowOnly(0, 10, 22, 22, new SKColor(0, 0, 0, isLight ? (byte)38 : (byte)90)))
        using (var shadowPaint = new SKPaint { Color = SKColors.Black, IsAntialias = true, ImageFilter = shadowFilter })
        {
            canvas.DrawRoundRect(rect, radius, radius, shadowPaint);
        }

        canvas.Save();
        using (var path = new SKPath())
        {
            path.AddRoundRect(rect, radius, radius);
            canvas.ClipPath(path, SKClipOperation.Intersect, true);
        }

        using (var paint = new SKPaint { IsAntialias = true, FilterQuality = SKFilterQuality.High })
        using (var image = SKImage.FromBitmap(bitmap))
        {
            canvas.DrawImage(image, rect, paint);
        }

        canvas.Restore();

        using (var border = new SKPaint
               {
                   IsAntialias = true,
                   Style = SKPaintStyle.Stroke,
                   StrokeWidth = 2.5f,
                   Color = isLight ? new SKColor(255, 255, 255, 210) : new SKColor(255, 255, 255, 120),
               })
        {
            canvas.DrawRoundRect(rect, radius, radius, border);
        }
    }

    private static void DrawEmptyState(SKCanvas canvas, bool isLight, SKColor muted, SKColor accent, SKTypeface typeface)
    {
        using var titleFont = new SKFont(typeface, 48) { Subpixel = true, Edging = SKFontEdging.SubpixelAntialias };
        using var titlePaint = new SKPaint
        {
            Color = isLight ? new SKColor(30, 41, 59, 190) : new SKColor(255, 255, 255, 200),
            IsAntialias = true,
            TextAlign = SKTextAlign.Center,
        };
        canvas.DrawText(Localization.T("还没有添加附件"), 1920, 1220, titleFont, titlePaint);

        using var hintFont = new SKFont(typeface, 30);
        using var hintPaint = new SKPaint { Color = muted, IsAntialias = true, TextAlign = SKTextAlign.Center };
        canvas.DrawText(Localization.T("在编辑页的「附件」中添加图片，导出时会单独排布成这一页"), 1920, 1290, hintFont, hintPaint);
    }

    private static void DrawFooter(SKCanvas canvas, bool isLight, SKColor muted, SKColor faint, SKTypeface typeface)
    {
        using (var linePaint = new SKPaint { Color = faint, IsAntialias = true })
        {
            canvas.DrawRect(new SKRect(220, 2068, 3620, 2069), linePaint);
        }

        using var footerFont = new SKFont(typeface, 26);
        using var footerPaint = new SKPaint { Color = ColorUtil.WithAlpha(muted, 150), IsAntialias = true };
        canvas.DrawText(Localization.Translate("本周家庭作业  ·  附件页"), 220, 2110, footerFont, footerPaint);

        using var rightPaint = new SKPaint { Color = ColorUtil.WithAlpha(muted, 150), IsAntialias = true, TextAlign = SKTextAlign.Right };
        canvas.DrawText(Localization.T("与主图同时导出"), 3620, 2110, footerFont, rightPaint);
    }
}
