using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HomeworkCanvas.Models;
using HomeworkCanvas.Services;
using SkiaSharp;

namespace HomeworkCanvas.Rendering;

public sealed record FontOption(string Family, string DisplayName, string? FilePath = null)
{
    public override string ToString() => DisplayName;
}

public static class FontProvider
{
    private static readonly Dictionary<(string Family, string? Path, int Weight, int Width, SKFontStyleSlant Slant), SKTypeface> Cache = new();
    private static List<FontOption>? _systemFonts;

    private static readonly Dictionary<string, string> LocalizedNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Microsoft YaHei UI"] = "微软雅黑 UI",
        ["Microsoft YaHei"] = "微软雅黑",
        ["Microsoft JhengHei"] = "微软正黑体",
        ["DengXian"] = "等线",
        ["SimHei"] = "黑体",
        ["SimSun"] = "宋体",
        ["KaiTi"] = "楷体",
        ["FangSong"] = "仿宋",
        ["NSimSun"] = "新宋体",
        ["Segoe UI"] = "Segoe UI",
        ["Segoe UI Variable Display"] = "Segoe UI Variable Display",
        ["Arial"] = "Arial",
        ["Calibri"] = "Calibri",
        ["Cambria"] = "Cambria",
        ["Georgia"] = "Georgia",
        ["Times New Roman"] = "Times New Roman",
    };

    public static IReadOnlyList<FontOption> GetSystemFonts()
    {
        if (_systemFonts != null)
        {
            return _systemFonts;
        }

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<FontOption>();

        void Add(string family, string? path = null)
        {
            if (string.IsNullOrWhiteSpace(family) || !names.Add(family))
            {
                return;
            }

            var display = LocalizedNames.TryGetValue(family, out var localized) ? localized : family;
            result.Add(new FontOption(family, display, path));
        }

        Add("Microsoft YaHei UI");

        try
        {
            foreach (var family in SKFontManager.Default.FontFamilies.OrderBy(f => f, StringComparer.CurrentCultureIgnoreCase))
            {
                if (IsIconFont(family))
                {
                    continue;
                }

                Add(family);
            }
        }
        catch
        {
            // Font enumeration is best-effort; the default font is always available.
        }

        Add("Microsoft YaHei");
        Add("DengXian");
        Add("SimHei");
        Add("SimSun");
        Add("KaiTi");

        _systemFonts = result
            .OrderBy(f => f.DisplayName == "微软雅黑 UI" ? 0 : 1)
            .ThenBy(f => f.DisplayName, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        return _systemFonts;
    }

    public static void RegisterCustomFont(FontOption option)
    {
        _systemFonts ??= GetSystemFonts().ToList();
        _systemFonts.RemoveAll(f => string.Equals(f.FilePath, option.FilePath, StringComparison.OrdinalIgnoreCase));
        _systemFonts.Insert(0, option);
    }

    private static bool IsIconFont(string family)
    {
        var n = family.ToLowerInvariant();
        return n.Contains("wingdings")
            || n.Contains("webdings")
            || n.Contains("marlett")
            || n.Contains("symbol")
            || n.Contains("mdl2")
            || n.Contains("fluent icons")
            || n.Contains("emoji")
            || n.Contains("hololens")
            || n.Contains("games")
            || n.Contains("audio");
    }

    public static SKTypeface Resolve(BoardDocument board, SKFontStyle style)
    {
        return Resolve(board.FontFamily, board.FontFilePath, style);
    }

    public static SKTypeface Resolve(string family, string? filePath, SKFontStyle style)
    {
        var key = (family, filePath, style.Weight, style.Width, style.Slant);
        if (Cache.TryGetValue(key, out var cached))
        {
            return cached;
        }

        SKTypeface? typeface = null;

        if (!string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath))
        {
            try
            {
                typeface = SKTypeface.FromFile(filePath);
            }
            catch
            {
                typeface = null;
            }
        }

        typeface ??= SKFontManager.Default.MatchFamily(family, style);
        typeface ??= SKFontManager.Default.MatchFamily("Microsoft YaHei UI", style);
        typeface ??= SKFontManager.Default.MatchFamily("Microsoft YaHei", style);

        if (typeface == null)
        {
            var fallbackPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts", "msyh.ttc");
            typeface = File.Exists(fallbackPath) ? SKTypeface.FromFile(fallbackPath) : SKTypeface.Default;
        }

        Cache[key] = typeface;
        return typeface;
    }

    public static bool SupportsChinese(SKTypeface typeface)
    {
        try
        {
            return typeface.GetGlyph('数') != 0 && typeface.GetGlyph('学') != 0;
        }
        catch
        {
            return false;
        }
    }
}
