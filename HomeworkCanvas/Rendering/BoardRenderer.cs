using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HomeworkCanvas.Models;
using HomeworkCanvas.Services;
using SkiaSharp;

namespace HomeworkCanvas.Rendering;

public static class BoardRenderer
{
    public static BoardLayoutPlan BuildPlan(BoardDocument board, bool? allowTwoPages = null)
    {
        return BoardLayout.Build(board, allowTwoPages ?? board.AllowTwoPages);
    }

    public static List<byte[]> RenderAllPng(BoardDocument board, bool? allowTwoPages = null, int width = 3840, int page = 96)
    {
        var plan = BuildPlan(board, allowTwoPages);
        var pages = new List<byte[]>();
        for (var i = 0; i < plan.Pages.Count; i++)
        {
            pages.Add(RenderPagePng(board, plan, i, width, page));
        }

        return pages;
    }

    public static byte[] RenderPagePng(BoardDocument board, BoardLayoutPlan plan, int pageIndex, int width = 3840, int quality = 96)
    {
        var scale = width / (float)BackgroundPainter.DesignWidth;
        var height = (int)Math.Round(BackgroundPainter.DesignHeight * scale);
        using var surface = SKSurface.Create(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul));
        var canvas = surface.Canvas;
        canvas.Clear(SKColors.Black);
        canvas.Scale(scale);
        DrawBoard(canvas, board, plan, pageIndex);
        canvas.Flush();
        using var image = surface.Snapshot();
        using var data = image.Encode(SKEncodedImageFormat.Png, quality);
        return data.ToArray();
    }

    public static void DrawBoard(SKCanvas canvas, BoardDocument board, BoardLayoutPlan plan, int pageIndex)
    {
        board.Normalize();
        var page = plan.Pages[Math.Clamp(pageIndex, 0, plan.Pages.Count - 1)];
        var accent = ColorUtil.Parse(board.DetailColor, new SKColor(34, 211, 238));
        BackgroundPainter.Paint(canvas, board.Background, accent);

        var c1 = ColorUtil.Parse(board.Background.Color1, new SKColor(11, 18, 32));
        var c2 = ColorUtil.Parse(board.Background.Color2, new SKColor(22, 50, 74));
        var isLight = ColorUtil.IsLight(ColorUtil.Mix(c1, c2, 0.5f));
        var muted = isLight ? new SKColor(30, 41, 59, 165) : new SKColor(255, 255, 255, 168);
        var faint = isLight ? new SKColor(15, 23, 42, 26) : new SKColor(255, 255, 255, 28);
        var typeface = FontProvider.Resolve(board, SKFontStyle.Bold);

        DrawHeader(canvas, board, plan, page, isLight, muted, faint, accent, typeface);

        if (plan.Pages.All(p => p.Sections.Count == 0))
        {
            DrawEmptyState(canvas, isLight, muted, accent, typeface);
        }
        else
        {
            DrawPageContent(canvas, board, plan, page, isLight, muted, faint, typeface);
        }

        DrawFooter(canvas, plan, pageIndex, isLight, muted, faint, typeface);
    }

    private static void DrawHeader(
        SKCanvas canvas,
        BoardDocument board,
        BoardLayoutPlan plan,
        PageLayout page,
        bool isLight,
        SKColor muted,
        SKColor faint,
        SKColor accent,
        SKTypeface typeface)
    {
        // Decorative rings in the header corner.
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
        canvas.DrawRect(new SKRect(220, 122, 286, 129), new SKPaint { Color = accent, IsAntialias = true });
        canvas.DrawText(Localization.Translate("WEEKLY HOMEWORK  ·  本周家庭作业"), 306, 148, smallFont, eyebrowPaint);

        var title = string.IsNullOrWhiteSpace(board.Title)
            ? Localization.T("本周家庭作业")
            : Localization.Translate(board.Title.Trim());
        var titleColor = ColorUtil.Parse(board.TitleColor, SKColors.White);
        var titleSize = 156f;
        using (var measure = new SKFont(typeface, titleSize))
        {
            var width = measure.MeasureText(title);
            if (width > 2450)
            {
                titleSize = Math.Max(88, titleSize * 2450 / width);
            }
        }

        using var titleFont = new SKFont(typeface, titleSize) { Subpixel = true, Edging = SKFontEdging.SubpixelAntialias };
        using var titlePaint = new SKPaint { Color = titleColor, IsAntialias = true };
        canvas.DrawText(title, 218, 342, titleFont, titlePaint);

        var contentSections = board.ContentSections;
        var itemCount = contentSections.Sum(s => s.Items.Count(i => !string.IsNullOrWhiteSpace(i.Text)));
        var summary = contentSections.Count == 0
            ? "等待添加本周的作业"
            : $"{contentSections.Count} 个学科  ·  {itemCount} 项作业";
        if (plan.Pages.Count > 1)
        {
            summary += $"  ·  第 {page.PageNumber} / {plan.Pages.Count} 页";
        }

        summary = Localization.Translate(summary);
        using var summaryFont = new SKFont(typeface, 33) { Subpixel = true, Edging = SKFontEdging.SubpixelAntialias };
        using var summaryPaint = new SKPaint { Color = muted, IsAntialias = true };
        canvas.DrawText(summary, 222, 404, summaryFont, summaryPaint);

        board.Normalize();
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

    private static void DrawPageContent(
        SKCanvas canvas,
        BoardDocument board,
        BoardLayoutPlan plan,
        PageLayout page,
        bool isLight,
        SKColor muted,
        SKColor faint,
        SKTypeface typeface)
    {
        var metrics = plan.Metrics;
        var used = page.Sections.Sum(s =>
            s.HeadingHeight + 8 + s.Rows.Count * metrics.CardHeight +
            Math.Max(0, s.Rows.Count - 1) * metrics.CardGapY) +
            Math.Max(0, page.Sections.Count - 1) * metrics.SectionGap;

        var offset = plan.Pages.Count == 1
            ? Math.Min(200, Math.Max(0, (plan.AvailableHeight - used) * 0.34f))
            : 0f;

        var y = plan.ContentTop + offset;

        if (page.Sections.Count == 1 && used < plan.AvailableHeight * 0.72f)
        {
            DrawSparseWatermark(canvas, board, page.Sections[0], isLight);
        }

        foreach (var section in page.Sections)
        {
            DrawSection(canvas, board, section, y, metrics, isLight, muted, faint, typeface);
            var sectionHeight = section.HeadingHeight + 8 + section.Rows.Count * metrics.CardHeight +
                                Math.Max(0, section.Rows.Count - 1) * metrics.CardGapY;
            y += sectionHeight + metrics.SectionGap;
        }
    }

    private static void DrawSection(
        SKCanvas canvas,
        BoardDocument board,
        SectionLayout section,
        float y,
        LayoutMetrics metrics,
        bool isLight,
        SKColor muted,
        SKColor faint,
        SKTypeface typeface)
    {
        var titleColor = ColorUtil.Parse(board.EffectiveTitleColor(section.Section), SKColors.White);
        var detailColor = ColorUtil.Parse(board.EffectiveDetailColor(section.Section), new SKColor(34, 211, 238));
        var headingFontSize = section.HeadingFontSize;
        var headingText = section.HeadingText;

        using (var collect = new SKFont(typeface, headingFontSize))
        {
            var width = collect.MeasureText(headingText);
            if (width > BoardLayout.ContentWidth * 0.82f)
            {
                headingFontSize = Math.Max(46, headingFontSize * (BoardLayout.ContentWidth * 0.82f) / width);
            }
        }

        var numberText = ColorUtil.NumberToChinese(section.Number) + ".";
        using var numberFont = new SKFont(typeface, headingFontSize)
        {
            Subpixel = true,
            Edging = SKFontEdging.SubpixelAntialias,
        };
        using var numberPaint = new SKPaint { Color = detailColor, IsAntialias = true };
        var numberWidth = numberFont.MeasureText(numberText);
        var numberBaseline = y + headingFontSize * 0.98f;

        using (var barPaint = new SKPaint
               {
                   Color = ColorUtil.WithAlpha(detailColor, 215),
                   IsAntialias = true,
               })
        {
            canvas.DrawRoundRect(new SKRect(220, y + headingFontSize * 0.22f, 230, y + headingFontSize * 0.95f), 5, 5, barPaint);
        }

        canvas.DrawText(numberText, 252, numberBaseline, numberFont, numberPaint);

        using var headingFont = new SKFont(typeface, headingFontSize)
        {
            Subpixel = true,
            Edging = SKFontEdging.SubpixelAntialias,
        };
        using var headingPaint = new SKPaint { Color = titleColor, IsAntialias = true };
        var textX = 252 + numberWidth + headingFontSize * 0.10f;
        canvas.DrawText(headingText, textX, numberBaseline, headingFont, headingPaint);

        var headingWidth = headingFont.MeasureText(headingText);
        var lineStart = Math.Min(textX + headingWidth + 28, BoardLayout.ContentRight - 80);
        if (lineStart < BoardLayout.ContentRight)
        {
            using var shader = SKShader.CreateLinearGradient(
                new SKPoint(lineStart, 0),
                new SKPoint(BoardLayout.ContentRight, 0),
                new[] { ColorUtil.WithAlpha(detailColor, 100), new SKColor(0, 0, 0, 0) },
                new[] { 0f, 1f },
                SKShaderTileMode.Clamp);
            using var paint = new SKPaint { Shader = shader, IsAntialias = true };
            canvas.DrawRect(new SKRect(lineStart, numberBaseline + 14, BoardLayout.ContentRight, numberBaseline + 16), paint);
        }

        var cardY = y + section.HeadingHeight + 8;
        foreach (var row in section.Rows)
        {
            var x = 220f;
            foreach (var card in row.Cards)
            {
                DrawCard(canvas, board, card, section, x, cardY, metrics, isLight, typeface);
                x += card.Width + metrics.CardGapX;
            }

            cardY += metrics.CardHeight + metrics.CardGapY;
        }
    }

    private static void DrawCard(
        SKCanvas canvas,
        BoardDocument board,
        CardLayout card,
        SectionLayout section,
        float x,
        float y,
        LayoutMetrics metrics,
        bool isLight,
        SKTypeface typeface)
    {
        var fill = ColorUtil.Parse(board.EffectiveDetailColor(section.Section, card.Item), new SKColor(34, 211, 238));
        var textColor = ColorUtil.ContrastText(fill);
        var numberColor = ColorUtil.NumberAccent(fill);
        var rect = new SKRect(x, y, x + card.Width, y + metrics.CardHeight);
        var radius = metrics.CardHeight * 0.44f;

        using (var shadowFilter = SKImageFilter.CreateDropShadowOnly(0, 12, 24, 24, new SKColor(0, 0, 0, isLight ? (byte)38 : (byte)86)))
        using (var shadowPaint = new SKPaint { Color = SKColors.Black, IsAntialias = true, ImageFilter = shadowFilter })
        {
            canvas.DrawRoundRect(rect, radius, radius, shadowPaint);
        }

        using (var shader = SKShader.CreateLinearGradient(
                   new SKPoint(rect.Left, rect.Top),
                   new SKPoint(rect.Right, rect.Bottom),
                   new[] { ColorUtil.Lighten(fill, 0.075f), fill, ColorUtil.Darken(fill, 0.085f) },
                   new[] { 0f, 0.52f, 1f },
                   SKShaderTileMode.Clamp))
        using (var fillPaint = new SKPaint { Shader = shader, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, radius, radius, fillPaint);
        }

        using (var borderPaint = new SKPaint
               {
                   IsAntialias = true,
                   Style = SKPaintStyle.Stroke,
                   StrokeWidth = 2,
                   Color = ColorUtil.WithAlpha(textColor, isLight ? (byte)30 : (byte)48),
               })
        {
            canvas.DrawRoundRect(rect, radius, radius, borderPaint);
        }

        var padLeft = metrics.CardFont * 0.52f;
        var gap = metrics.CardFont * 0.30f;
        using var indexFont = new SKFont(typeface, card.IndexFontSize)
        {
            Subpixel = true,
            Edging = SKFontEdging.SubpixelAntialias,
        };
        using var textFont = new SKFont(typeface, card.TextFontSize)
        {
            Subpixel = true,
            Edging = SKFontEdging.SubpixelAntialias,
        };

        var indexText = card.Number + ".";
        var indexWidth = indexFont.MeasureText(indexText);
        var baseline = rect.MidY - (textFont.Metrics.Ascent + textFont.Metrics.Descent) / 2f;
        var indexBaseline = rect.MidY - (indexFont.Metrics.Ascent + indexFont.Metrics.Descent) / 2f;

        using var indexPaint = new SKPaint { Color = numberColor, IsAntialias = true };
        canvas.DrawText(indexText, rect.Left + padLeft, indexBaseline, indexFont, indexPaint);

        var dividerX = rect.Left + padLeft + indexWidth + gap * 0.46f;
        using (var dividerPaint = new SKPaint
               {
                   Color = ColorUtil.WithAlpha(textColor, 64),
                   IsAntialias = true,
               })
        {
            canvas.DrawRoundRect(
                new SKRect(dividerX, rect.MidY - metrics.CardHeight * 0.19f, dividerX + 2, rect.MidY + metrics.CardHeight * 0.19f),
                1,
                1,
                dividerPaint);
        }

        using var textPaint = new SKPaint { Color = textColor, IsAntialias = true };
        canvas.DrawText(card.Text, dividerX + gap, baseline, textFont, textPaint);
    }

    private static void DrawSparseWatermark(SKCanvas canvas, BoardDocument board, SectionLayout section, bool isLight)
    {
        var detailColor = ColorUtil.Parse(board.EffectiveDetailColor(section.Section), new SKColor(34, 211, 238));
        var titleColor = ColorUtil.Parse(board.EffectiveTitleColor(section.Section), SKColors.White);
        var subjectName = Localization.Subject(section.Section.SubjectName);
        var glyph = string.IsNullOrWhiteSpace(subjectName)
            ? "A"
            : subjectName[..1];

        using var font = new SKFont(FontProvider.Resolve(board, SKFontStyle.Bold), 780)
        {
            Edging = SKFontEdging.Antialias,
        };
        using var paint = new SKPaint
        {
            Color = ColorUtil.WithAlpha(titleColor, isLight ? (byte)18 : (byte)22),
            IsAntialias = true,
            TextAlign = SKTextAlign.Right,
        };
        canvas.DrawText(glyph, 3590, 2040, font, paint);

        using var ring = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 2,
            Color = ColorUtil.WithAlpha(detailColor, isLight ? (byte)30 : (byte)34),
        };
        canvas.DrawCircle(3120, 1690, 380, ring);
        canvas.DrawCircle(3120, 1690, 470, ring);
    }

    private static void DrawEmptyState(SKCanvas canvas, bool isLight, SKColor muted, SKColor accent, SKTypeface typeface)
    {
        var center = new SKPoint(1920, 1230);
        using (var ringPaint = new SKPaint
               {
                   IsAntialias = true,
                   Style = SKPaintStyle.Stroke,
                   StrokeWidth = 2,
                   Color = ColorUtil.WithAlpha(accent, 60),
               })
        {
            canvas.DrawCircle(center, 132, ringPaint);
            canvas.DrawCircle(center, 168, ringPaint);
        }

        using var iconFont = new SKFont(typeface, 62);
        using var iconPaint = new SKPaint { Color = ColorUtil.WithAlpha(accent, 180), IsAntialias = true, TextAlign = SKTextAlign.Center };
        canvas.DrawText("+", center.X, center.Y + 22, iconFont, iconPaint);

        using var titleFont = new SKFont(typeface, 54) { Subpixel = true, Edging = SKFontEdging.SubpixelAntialias };
        using var titlePaint = new SKPaint { Color = isLight ? new SKColor(30, 41, 59, 200) : new SKColor(255, 255, 255, 210), IsAntialias = true, TextAlign = SKTextAlign.Center };
        canvas.DrawText(Localization.T("还没有添加本周作业"), 1920, 1510, titleFont, titlePaint);

        using var hintFont = new SKFont(typeface, 32);
        using var hintPaint = new SKPaint { Color = muted, IsAntialias = true, TextAlign = SKTextAlign.Center };
        canvas.DrawText(Localization.T("回到编辑页，添加学科与内容后即可生成"), 1920, 1580, hintFont, hintPaint);
    }

    private static void DrawFooter(SKCanvas canvas, BoardLayoutPlan plan, int pageIndex, bool isLight, SKColor muted, SKColor faint, SKTypeface typeface)
    {
        using (var linePaint = new SKPaint { Color = faint, IsAntialias = true })
        {
            canvas.DrawRect(new SKRect(220, 2068, 3620, 2069), linePaint);
        }

        using var footerFont = new SKFont(typeface, 26);
        using var footerPaint = new SKPaint { Color = ColorUtil.WithAlpha(muted, 150), IsAntialias = true };
        canvas.DrawText(Localization.Translate("作业画板  ·  Homework Canvas"), 220, 2110, footerFont, footerPaint);

        var right = plan.Pages.Count > 1
            ? $"第 {pageIndex + 1} 页  /  共 {plan.Pages.Count} 页"
            : "本周事，本周毕";
        using var rightPaint = new SKPaint { Color = ColorUtil.WithAlpha(muted, 150), IsAntialias = true, TextAlign = SKTextAlign.Right };
        canvas.DrawText(Localization.Translate(right), 3620, 2110, footerFont, rightPaint);
    }
}
