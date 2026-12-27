using System;
using System.Collections.Generic;
using System.Linq;
using HomeworkCanvas.Models;
using HomeworkCanvas.Services;
using SkiaSharp;

namespace HomeworkCanvas.Rendering;

public sealed class CardLayout
{
    public HomeworkItem Item { get; init; } = new();
    public int Number { get; init; }
    public string Text { get; init; } = "";
    public float Width { get; init; }
    public float TextFontSize { get; init; }
    public float IndexFontSize { get; init; }
}

public sealed class ItemRowLayout
{
    public List<CardLayout> Cards { get; } = new();
}

public sealed class SectionLayout
{
    public SubjectSection Section { get; init; } = new();
    public int Number { get; init; }
    public float HeadingFontSize { get; init; }
    public float HeadingHeight { get; init; }
    public bool Continued { get; set; }
    public List<ItemRowLayout> Rows { get; } = new();
    public string HeadingText => Continued
        ? Localization.Subject(Section.SubjectName) + Localization.T("（续）")
        : Localization.Subject(Section.SubjectName);
}

public sealed class PageLayout
{
    public int PageNumber { get; set; }
    public List<SectionLayout> Sections { get; } = new();
    public float UsedHeight { get; set; }
}

public sealed class BoardLayoutPlan
{
    public List<PageLayout> Pages { get; } = new();
    public LayoutMetrics Metrics { get; init; } = LayoutMetrics.Levels[0];
    public bool IsTwoPage => Pages.Count > 1;
    public string? Warning { get; set; }
    public float ContentTop { get; init; } = BoardLayout.ContentTop;
    public float ContentBottom { get; init; } = BoardLayout.ContentBottom;
    public float AvailableHeight => ContentBottom - ContentTop;
}

public sealed record LayoutMetrics(
    int Level,
    float HeadingFont,
    float CardFont,
    float CardHeight,
    float CardGapX,
    float CardGapY,
    float SectionGap)
{
    public static readonly LayoutMetrics[] Levels =
    {
        new(-3, 150, 112, 254, 32, 26, 54),
        new(-2, 136, 96, 220, 30, 24, 50),
        new(-1, 120, 82, 194, 28, 20, 42),
        new(0, 106, 72, 168, 24, 18, 36),
        new(1, 96, 64, 152, 22, 16, 32),
        new(2, 88, 58, 138, 20, 14, 28),
        new(3, 82, 52, 126, 18, 12, 25),
        new(4, 76, 47, 116, 17, 11, 22),
        new(5, 70, 42, 104, 16, 10, 20),
        new(6, 64, 38, 94, 14, 9, 18),
    };
}

public static class BoardLayout
{
    public const float CanvasWidth = 3840;
    public const float CanvasHeight = 2160;
    public const float MarginX = 220;
    public const float ContentRight = 3620;
    public const float ContentTop = 480;
    public const float ContentBottom = 2020;
    public const float ContentWidth = ContentRight - MarginX;
    public const float AvailableHeight = ContentBottom - ContentTop;

    public static BoardLayoutPlan Build(BoardDocument board, bool allowTwoPages)
    {
        var sections = board.ContentSections;
        var plan = new BoardLayoutPlan();

        if (sections.Count == 0)
        {
            plan.Pages.Add(new PageLayout { PageNumber = 1 });
            return plan;
        }

        LayoutMetrics? bestSingle = null;
        BoardLayoutPlan? singlePlan = null;

        foreach (var metrics in LayoutMetrics.Levels)
        {
            var candidate = TryBuildSingle(board, sections, metrics);
            if (candidate != null)
            {
                bestSingle = metrics;
                singlePlan = candidate;
                break;
            }
        }

        if (bestSingle == null)
        {
            // Even the most compact layout is too tall for one page.
        }
        else if (!allowTwoPages || bestSingle.CardFont >= 56)
        {
            return singlePlan!;
        }

        if (allowTwoPages)
        {
            foreach (var metrics in LayoutMetrics.Levels)
            {
                var candidate = TryBuildTwoPages(board, sections, metrics);
                if (candidate != null)
                {
                    candidate.Warning = Localization.T("内容较多，已自动分为两页。");
                    return candidate;
                }
            }
        }

        if (singlePlan != null)
        {
            singlePlan.Warning = Localization.T("内容非常多，已尽量缩小以放入一页；建议开启两页模式。");
            return singlePlan;
        }

        // Fallback: most compact metrics, two pages (may still overflow on extreme input).
        var fallback = TryBuildTwoPages(board, sections, LayoutMetrics.Levels[^1])
                       ?? BuildForcedTwoPages(board, sections, LayoutMetrics.Levels[^1]);
        fallback.Warning = Localization.T("内容非常多，已按最小字号分为两页，部分内容可能被裁切。");
        return fallback;
    }

    private static BoardLayoutPlan? TryBuildSingle(BoardDocument board, List<SubjectSection> sections, LayoutMetrics metrics)
    {
        var computed = ComputeSections(board, sections, metrics);
        var total = computed.Sum(s => s.HeadingHeight + 8 + s.Rows.Count * metrics.CardHeight + Math.Max(0, s.Rows.Count - 1) * metrics.CardGapY)
                    + Math.Max(0, computed.Count - 1) * metrics.SectionGap;

        if (total > AvailableHeight + 0.5f)
        {
            return null;
        }

        var page = new PageLayout { PageNumber = 1, UsedHeight = total };
        page.Sections.AddRange(computed);
        var plan = new BoardLayoutPlan { Metrics = metrics };
        plan.Pages.Add(page);
        return plan;
    }

    private static BoardLayoutPlan? TryBuildTwoPages(BoardDocument board, List<SubjectSection> sections, LayoutMetrics metrics)
    {
        var computed = ComputeSections(board, sections, metrics);
        var pages = Paginate(computed, metrics, 2);
        if (pages == null)
        {
            return null;
        }

        var plan = new BoardLayoutPlan { Metrics = metrics };
        plan.Pages.AddRange(pages);
        return plan;
    }

    private static BoardLayoutPlan BuildForcedTwoPages(BoardDocument board, List<SubjectSection> sections, LayoutMetrics metrics)
    {
        var computed = ComputeSections(board, sections, metrics);
        var pages = Paginate(computed, metrics, 2) ?? new List<PageLayout> { new() { PageNumber = 1 } };
        var plan = new BoardLayoutPlan { Metrics = metrics };
        plan.Pages.AddRange(pages);
        return plan;
    }

    private static List<PageLayout>? Paginate(List<SectionLayout> sections, LayoutMetrics metrics, int maxPages)
    {
        var pages = new List<PageLayout> { new() { PageNumber = 1 } };
        var page = pages[0];
        var y = 0f;
        var pageHasContent = false;

        foreach (var section in sections)
        {
            var rows = section.Rows;
            var rowIndex = 0;
            var continued = false;

            while (rowIndex < rows.Count)
            {
                // A heading must be followed by at least one row on the page.
                if (y + section.HeadingHeight + 8 + metrics.CardHeight > AvailableHeight + 0.5f)
                {
                    if (pageHasContent)
                    {
                        if (pages.Count >= maxPages)
                        {
                            return null;
                        }

                        page = new PageLayout { PageNumber = pages.Count + 1 };
                        pages.Add(page);
                        y = 0;
                        pageHasContent = false;
                        // The section has not started yet, so the heading is not a continuation.
                        continued = rowIndex > 0;
                        continue;
                    }
                }

                var pageSection = new SectionLayout
                {
                    Section = section.Section,
                    Number = section.Number,
                    HeadingFontSize = section.HeadingFontSize,
                    HeadingHeight = section.HeadingHeight,
                    Continued = continued,
                };
                page.Sections.Add(pageSection);
                y += section.HeadingHeight + 8;
                pageHasContent = true;

                while (rowIndex < rows.Count)
                {
                    var needed = metrics.CardHeight + (pageSection.Rows.Count > 0 ? metrics.CardGapY : 0);
                    if (y + needed > AvailableHeight + 0.5f)
                    {
                        break;
                    }

                    pageSection.Rows.Add(rows[rowIndex]);
                    y += needed;
                    rowIndex++;
                }

                if (rowIndex < rows.Count)
                {
                    if (pages.Count >= maxPages)
                    {
                        return null;
                    }

                    page.UsedHeight = y;
                    page = new PageLayout { PageNumber = pages.Count + 1 };
                    pages.Add(page);
                    y = 0;
                    pageHasContent = false;
                    continued = true;
                    continue;
                }

                y += metrics.SectionGap;
                page.UsedHeight = y;
            }
        }

        if (pages.Count == 0)
        {
            pages.Add(new PageLayout { PageNumber = 1 });
        }

        foreach (var p in pages)
        {
            p.UsedHeight = Math.Max(0, p.UsedHeight - metrics.SectionGap);
        }

        return pages;
    }

    private static List<SectionLayout> ComputeSections(BoardDocument board, List<SubjectSection> sections, LayoutMetrics metrics)
    {
        var result = new List<SectionLayout>();
        var number = 0;

        var typeface = FontProvider.Resolve(board, SKFontStyle.Bold);

        foreach (var section in sections)
        {
            number++;
            var headingFont = metrics.HeadingFont;
            using (var font = new SKFont(typeface, headingFont))
            {
                var nameWidth = font.MeasureText(section.SubjectName);
                var maxNameWidth = ContentWidth * 0.58f;
                if (nameWidth > maxNameWidth && nameWidth > 0)
                {
                    headingFont = Math.Max(48, headingFont * maxNameWidth / nameWidth);
                }
            }

            var layout = new SectionLayout
            {
                Section = section,
                Number = number,
                HeadingFontSize = headingFont,
                HeadingHeight = headingFont * 1.25f + 4,
            };

            var items = section.Items.Where(i => !string.IsNullOrWhiteSpace(i.Text)).ToList();
            if (items.Count == 0)
            {
                continue;
            }

            var minWidth = items.Count switch
            {
                1 => Math.Max(1200, metrics.CardFont * 11),
                2 => Math.Max(760, metrics.CardFont * 7.4f),
                _ => Math.Max(340, metrics.CardFont * 3.8f),
            };

            var row = new ItemRowLayout();
            var rowWidth = 0f;

            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];
                var card = CreateCard(board, section, item, i + 1, metrics, typeface, minWidth);
                var extra = row.Cards.Count > 0 ? metrics.CardGapX : 0;
                if (row.Cards.Count > 0 && rowWidth + extra + card.Width > ContentWidth + 0.5f)
                {
                    layout.Rows.Add(row);
                    row = new ItemRowLayout();
                    rowWidth = 0;
                    extra = 0;
                }

                row.Cards.Add(card);
                rowWidth += extra + card.Width;
            }

            if (row.Cards.Count > 0)
            {
                layout.Rows.Add(row);
            }

            result.Add(layout);
        }

        return result;
    }

    private static CardLayout CreateCard(
        BoardDocument board,
        SubjectSection section,
        HomeworkItem item,
        int number,
        LayoutMetrics metrics,
        SKTypeface typeface,
        float minWidth)
    {
        var indexFont = metrics.CardFont * 0.90f;
        var text = (item.Text ?? "").Replace('\r', ' ').Replace('\n', ' ').Trim();
        var indexText = number + ".";
        var padLeft = metrics.CardFont * 0.52f;
        var padRight = metrics.CardFont * 0.56f;
        var gap = metrics.CardFont * 0.30f;

        using var indexMeasureFont = new SKFont(typeface, indexFont);
        var indexWidth = indexMeasureFont.MeasureText(indexText);
        var availableText = ContentWidth - padLeft - indexWidth - gap - padRight;

        var textFont = metrics.CardFont;
        float textWidth;
        using (var measureFont = new SKFont(typeface, textFont))
        {
            textWidth = measureFont.MeasureText(text);
        }

        if (textWidth > availableText && availableText > 0)
        {
            var scaled = textFont * availableText / textWidth;
            textFont = Math.Max(metrics.CardFont * 0.56f, scaled);
            using var measureFont = new SKFont(typeface, textFont);
            textWidth = measureFont.MeasureText(text);

            if (textWidth > availableText)
            {
                text = Ellipsize(text, availableText, typeface, textFont);
                textWidth = availableText;
            }
        }

        var width = padLeft + indexWidth + gap + textWidth + padRight;
        width = Math.Clamp(width, minWidth, ContentWidth);

        return new CardLayout
        {
            Item = item,
            Number = number,
            Text = text,
            Width = width,
            TextFontSize = textFont,
            IndexFontSize = indexFont,
        };
    }

    private static string Ellipsize(string text, float maxWidth, SKTypeface typeface, float fontSize)
    {
        using var font = new SKFont(typeface, fontSize);
        const string ellipsis = "…";
        var low = 0;
        var high = text.Length;
        while (low < high)
        {
            var mid = (low + high + 1) / 2;
            var candidate = text[..mid] + ellipsis;
            if (font.MeasureText(candidate) <= maxWidth)
            {
                low = mid;
            }
            else
            {
                high = mid - 1;
            }
        }

        return low <= 0 ? ellipsis : text[..low] + ellipsis;
    }
}
