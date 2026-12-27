using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace HomeworkCanvas.Models;

public sealed class SubjectDefinition
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Accent { get; set; } = "#22D3EE";
    public string Category { get; set; } = "";
    public bool ShowOnHome { get; set; } = true;
    public bool IsBuiltIn { get; set; }
    public int SortOrder { get; set; }
    public List<string> FixedItems { get; set; } = new();
}

public sealed class HomeworkItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Text { get; set; } = "";
    /// <summary>Optional per-item card colour. Null means the section / board colour is used.</summary>
    public string? ColorOverride { get; set; }
    /// <summary>True when the item was auto-filled from the subject's weekly fixed items.</summary>
    public bool IsFixed { get; set; }
}

public sealed class SubjectSection
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string SubjectId { get; set; } = "";
    public string SubjectName { get; set; } = "";
    public string? TitleColorOverride { get; set; }
    public string? DetailColorOverride { get; set; }
    public List<HomeworkItem> Items { get; set; } = new();

    [JsonIgnore]
    public bool HasContent => Items.Any(i => !string.IsNullOrWhiteSpace(i.Text));
}

public sealed class BackgroundSpec
{
    public string Mode { get; set; } = "glass"; // solid | gradient | glass | acrylic
    public string Color1 { get; set; } = "#0B1220";
    public string Color2 { get; set; } = "#16324A";
    public int Angle { get; set; } = 135;
    public string PresetId { get; set; } = "midnight-glass";

    public BackgroundSpec Clone() => new()
    {
        Mode = Mode,
        Color1 = Color1,
        Color2 = Color2,
        Angle = Angle,
        PresetId = PresetId,
    };
}

public sealed class AttachmentItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string StoredPath { get; set; } = "";
    public string OriginalName { get; set; } = "";
    public int PixelWidth { get; set; }
    public int PixelHeight { get; set; }
    public string AddedAt { get; set; } = DateTime.Now.ToString("O");

    [JsonIgnore]
    public double AspectRatio => PixelHeight <= 0 ? 1.0 : (double)PixelWidth / PixelHeight;
}

public sealed class BoardDocument
{
    public string Title { get; set; } = "本周家庭作业";
    public string TitleColor { get; set; } = "#FFFFFF";
    public string DetailColor { get; set; } = "#22D3EE";
    public string FontFamily { get; set; } = "Microsoft YaHei UI";
    public string? FontFilePath { get; set; }
    public bool AllowTwoPages { get; set; } = true;
    public bool ExportAttachments { get; set; } = true;
    public DateTime PeriodStart { get; set; } = StartOfCurrentWeek();
    public DateTime PeriodEnd { get; set; } = StartOfCurrentWeek().AddDays(6);
    public BackgroundSpec Background { get; set; } = new();
    public List<SubjectSection> Sections { get; set; } = new();
    public List<AttachmentItem> Attachments { get; set; } = new();
    public DateTime LastEdited { get; set; } = DateTime.Now;

    public static DateTime StartOfCurrentWeek()
    {
        var today = DateTime.Today;
        var offset = ((int)today.DayOfWeek + 6) % 7; // Monday = 0
        return today.AddDays(-offset);
    }

    public void ResetPeriodToCurrentWeek()
    {
        PeriodStart = StartOfCurrentWeek();
        PeriodEnd = PeriodStart.AddDays(6);
    }

    /// <summary>Sections that actually contribute content to the rendered board.</summary>
    public List<SubjectSection> ContentSections =>
        Sections.Where(s => s.HasContent).ToList();

    public string EffectiveTitleColor(SubjectSection? section) =>
        section?.TitleColorOverride ?? TitleColor;

    public string EffectiveDetailColor(SubjectSection? section, HomeworkItem? item = null) =>
        item?.ColorOverride ?? section?.DetailColorOverride ?? DetailColor;

    public SubjectSection? FindSection(string id) => Sections.FirstOrDefault(s => s.Id == id);

    public void Normalize()
    {
        Background ??= new BackgroundSpec();
        Sections ??= new();
        Attachments ??= new();
        if (string.IsNullOrWhiteSpace(Title) || Title == "今日作业")
        {
            Title = "本周家庭作业";
        }

        if (PeriodStart == default)
        {
            PeriodStart = StartOfCurrentWeek();
        }

        if (PeriodEnd == default || PeriodEnd < PeriodStart)
        {
            PeriodEnd = PeriodStart.AddDays(6);
        }

        foreach (var section in Sections)
        {
            section.Items ??= new();
            foreach (var item in section.Items)
            {
                item.Text ??= "";
            }
        }
    }

    public BoardDocument DeepClone()
    {
        return new BoardDocument
        {
            Title = Title,
            TitleColor = TitleColor,
            DetailColor = DetailColor,
            FontFamily = FontFamily,
            FontFilePath = FontFilePath,
            AllowTwoPages = AllowTwoPages,
            ExportAttachments = ExportAttachments,
            PeriodStart = PeriodStart,
            PeriodEnd = PeriodEnd,
            LastEdited = LastEdited,
            Background = Background.Clone(),
            Attachments = Attachments.Select(a => new AttachmentItem
            {
                Id = a.Id,
                StoredPath = a.StoredPath,
                OriginalName = a.OriginalName,
                PixelWidth = a.PixelWidth,
                PixelHeight = a.PixelHeight,
                AddedAt = a.AddedAt,
            }).ToList(),
            Sections = Sections.Select(section => new SubjectSection
            {
                Id = section.Id,
                SubjectId = section.SubjectId,
                SubjectName = section.SubjectName,
                TitleColorOverride = section.TitleColorOverride,
                DetailColorOverride = section.DetailColorOverride,
                Items = section.Items.Select(item => new HomeworkItem
                {
                    Id = item.Id,
                    Text = item.Text,
                    ColorOverride = item.ColorOverride,
                    IsFixed = item.IsFixed,
                }).ToList(),
            }).ToList(),
        };
    }
}

public sealed class ArchivedSection
{
    public SubjectSection Section { get; set; } = new();
}

public sealed class HomeworkHistoryEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public DateTime GeneratedAt { get; set; } = DateTime.Now;
    public bool Exported { get; set; }
    public List<string> ImagePaths { get; set; } = new();
    public string? AttachmentImagePath { get; set; }
    public List<string> SubjectNames { get; set; } = new();
    public int ItemCount { get; set; }
    public BoardDocument Snapshot { get; set; } = new();
}

public sealed class ImportedFont
{
    public string DisplayName { get; set; } = "";
    public string FamilyName { get; set; } = "";
    public string FilePath { get; set; } = "";
}

public sealed class AppSettings
{
    public int SchemaVersion { get; set; } = 1;
    public List<SubjectDefinition> Subjects { get; set; } = new();
    public BoardDocument Board { get; set; } = new();
    public Dictionary<string, ArchivedSection> ArchivedSections { get; set; } = new();
    public List<HomeworkHistoryEntry> History { get; set; } = new();
    public List<ImportedFont> ImportedFonts { get; set; } = new();
    public string DefaultFontFamily { get; set; } = "Microsoft YaHei UI";
    public string? DefaultFontFilePath { get; set; }
    public bool IsBoardLocked { get; set; }
    public bool AutoWeeklyRollover { get; set; } = true;
    public string UiTheme { get; set; } = "glass";
    public string Language { get; set; } = "zh-CN";
    public string? LastExportFolder { get; set; }

    public SubjectDefinition? FindSubject(string id) => Subjects.FirstOrDefault(s => s.Id == id);
    public SubjectDefinition? FindSubjectByName(string name) =>
        Subjects.FirstOrDefault(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));
}

public static class SubjectCatalog
{
    public static List<SubjectDefinition> CreateDefaults()
    {
        var seeds = new (string Name, string Accent, string Category)[]
        {
            ("语文", "#22D3EE", "main"),
            ("数学", "#60A5FA", "main"),
            ("英语", "#A78BFA", "main"),
            ("道德与法治", "#4ADE80", "humanities"),
            ("历史", "#FBBF24", "humanities"),
            ("地理", "#2DD4BF", "humanities"),
            ("物理", "#F472B6", "science"),
            ("化学", "#FB923C", "science"),
            ("生物", "#34D399", "science"),
            ("科学", "#818CF8", "other"),
            ("信息技术", "#38BDF8", "other"),
            ("体育", "#FB7185", "other"),
            ("音乐", "#C084FC", "other"),
            ("美术", "#F59E0B", "other"),
            ("劳动", "#FACC15", "other"),
            ("心理健康", "#F9A8D4", "other"),
            ("书法", "#94A3B8", "other"),
        };

        return seeds.Select((s, i) => new SubjectDefinition
        {
            Name = s.Name,
            Accent = s.Accent,
            Category = s.Category,
            IsBuiltIn = true,
            SortOrder = i,
        }).ToList();
    }

    public static string InferCategory(string? name)
    {
        return name switch
        {
            "语文" or "数学" or "英语" => "main",
            "道德与法治" or "政治" or "历史" or "地理" => "humanities",
            "物理" or "化学" or "生物" => "science",
            _ => "other",
        };
    }
}

public static class SubjectCategoryCatalog
{
    public static readonly IReadOnlyList<(string Key, string Label)> All = new[]
    {
        ("main", "主科"),
        ("humanities", "文科"),
        ("science", "理科"),
        ("other", "其他"),
    };

    public static string Label(string? key)
    {
        foreach (var (k, label) in All)
        {
            if (string.Equals(k, key, StringComparison.OrdinalIgnoreCase))
            {
                return label;
            }
        }

        return "其他";
    }
}

public static class BackgroundPresets
{
    public sealed record Preset(
        string Id,
        string Name,
        string Mode,
        string Color1,
        string Color2,
        string SuggestedTitle,
        string SuggestedDetail);

    public static readonly IReadOnlyList<Preset> All = new List<Preset>
    {
        new("midnight-glass", "午夜玻璃", "glass", "#0B1220", "#16324A", "#FFFFFF", "#22D3EE"),
        new("twilight", "暮光渐变", "gradient", "#1E1035", "#4C1D95", "#FDF4FF", "#C084FC"),
        new("sea-salt", "海盐亚克力", "acrylic", "#082F3A", "#0E7490", "#ECFEFF", "#2DD4BF"),
        new("warm-cream", "暖阳奶油", "glass", "#F7F1E8", "#EAD7C3", "#3F2D20", "#F97316"),
        new("paper-white", "纯净白", "solid", "#F6F6F3", "#F6F6F3", "#111827", "#0EA5E9"),
        new("deep-space", "深空黑", "solid", "#08090C", "#08090C", "#FFFFFF", "#A3E635"),
        new("sakura", "樱花渐变", "gradient", "#FDF2F8", "#FBCFE8", "#831843", "#EC4899"),
        new("lime-fizz", "青柠亚克力", "acrylic", "#0F1F14", "#1A3A2A", "#F0FDF4", "#84CC16"),
    };

    public static Preset? Find(string id) => All.FirstOrDefault(p => p.Id == id);

    public static void Apply(BoardDocument board, Preset preset)
    {
        board.Background = new BackgroundSpec
        {
            Mode = preset.Mode,
            Color1 = preset.Color1,
            Color2 = preset.Color2,
            PresetId = preset.Id,
        };
    }
}

public static class HomeworkPalette
{
    public static readonly IReadOnlyList<string> Colors = new[]
    {
        "#FFFFFF", "#0F172A", "#F8FAFC", "#94A3B8",
        "#22D3EE", "#38BDF8", "#60A5FA", "#2563EB",
        "#6366F1", "#A855F7", "#C084FC", "#EC4899",
        "#F43F5E", "#F87171", "#F97316", "#FB923C",
        "#F59E0B", "#FBBF24", "#EAB308", "#A3E635",
        "#84CC16", "#22C55E", "#10B981", "#2DD4BF",
    };

    public static readonly IReadOnlyList<string> BackgroundColors = new[]
    {
        "#08090C", "#0B1220", "#101C2C", "#16324A",
        "#1E1035", "#2E1065", "#3B0764", "#4C1D95",
        "#082F3A", "#0E7490", "#064E3B", "#14532D",
        "#F6F6F3", "#F7F1E8", "#FDF2F8", "#FDE68A",
        "#E0F2FE", "#DBEAFE", "#EDE9FE", "#FCE7F3",
    };
}
