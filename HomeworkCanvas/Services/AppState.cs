using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using HomeworkCanvas.Models;
using HomeworkCanvas.Rendering;
using SkiaSharp;

namespace HomeworkCanvas.Services;

public sealed class AppState
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
    };

    public AppSettings Settings { get; private set; } = new();
    public BoardDocument Board => Settings.Board;
    public string DataDirectory { get; }
    public string AttachmentsDirectory { get; }
    public string FontsDirectory { get; }
    public string HistoryDirectory { get; }
    public string SettingsPath => Path.Combine(DataDirectory, "settings.json");
    public string? LastSaveError { get; private set; }
    public string? WeeklyRolloverNotice { get; set; }

    public AppState()
    {
        DataDirectory = AppPaths.DataDirectory;
        AttachmentsDirectory = AppPaths.AttachmentsDirectory;
        FontsDirectory = AppPaths.FontsDirectory;
        HistoryDirectory = AppPaths.HistoryDirectory;
    }

    public void Load()
    {
        try
        {
            Directory.CreateDirectory(DataDirectory);
            Directory.CreateDirectory(AttachmentsDirectory);
            Directory.CreateDirectory(FontsDirectory);
            Directory.CreateDirectory(HistoryDirectory);

            var loaded = false;
            if (File.Exists(SettingsPath))
            {
                try
                {
                    var json = File.ReadAllText(SettingsPath);
                    var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                    if (settings != null)
                    {
                        Settings = settings;
                        loaded = true;
                    }
                }
                catch
                {
                    try
                    {
                        File.Copy(SettingsPath, SettingsPath + ".broken", true);
                    }
                    catch
                    {
                        // Best effort only.
                    }
                }
            }

            if (!loaded)
            {
                Settings = CreateDefaultSettings();
            }

            EnsureDefaults();
            RegisterImportedFonts();
            ApplyWeeklyRollover();
            Save();
        }
        catch (Exception ex)
        {
            CrashLog.Write(ex, "State.Load");
            if (Settings.Subjects.Count == 0)
            {
                Settings = CreateDefaultSettings();
                EnsureDefaults();
            }
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(DataDirectory);
            var json = JsonSerializer.Serialize(Settings, JsonOptions);
            var temp = SettingsPath + ".tmp";
            File.WriteAllText(temp, json);
            File.Move(temp, SettingsPath, true);
            LastSaveError = null;
        }
        catch (Exception ex)
        {
            LastSaveError = ex.Message;
            CrashLog.Write(ex, "State.Save");
        }
    }

    private static AppSettings CreateDefaultSettings()
    {
        var settings = new AppSettings
        {
            Subjects = SubjectCatalog.CreateDefaults(),
        };
        ResetBoard(settings);
        return settings;
    }

    public static void ResetBoard(AppSettings settings)
    {
        var board = new BoardDocument();
        board.ResetPeriodToCurrentWeek();
        BackgroundPresets.Apply(board, BackgroundPresets.All[0]);
        board.FontFamily = string.IsNullOrWhiteSpace(settings.DefaultFontFamily)
            ? "Microsoft YaHei UI"
            : settings.DefaultFontFamily;
        board.FontFilePath = settings.DefaultFontFilePath;
        settings.Board = board;
        settings.IsBoardLocked = false;
    }

    private void EnsureDefaults()
    {
        Settings.Subjects ??= new List<SubjectDefinition>();
        if (Settings.Subjects.Count == 0)
        {
            Settings.Subjects = SubjectCatalog.CreateDefaults();
        }

        for (var i = 0; i < Settings.Subjects.Count; i++)
        {
            var subject = Settings.Subjects[i];
            if (string.IsNullOrWhiteSpace(subject.Id))
            {
                subject.Id = Guid.NewGuid().ToString("N");
            }

            if (string.IsNullOrWhiteSpace(subject.Name))
            {
                subject.Name = "未命名学科";
            }

            if (string.IsNullOrWhiteSpace(subject.Accent))
            {
                subject.Accent = HomeworkPalette.Colors[(i + 4) % HomeworkPalette.Colors.Count];
            }

            subject.FixedItems ??= new List<string>();
            if (string.IsNullOrWhiteSpace(subject.Category))
            {
                subject.Category = SubjectCatalog.InferCategory(subject.Name);
            }

            if (SubjectCategoryCatalog.Label(subject.Category) == "其他" &&
                !string.Equals(subject.Category, "other", StringComparison.OrdinalIgnoreCase))
            {
                subject.Category = "other";
            }

            subject.SortOrder = i;
        }

        Settings.Board ??= new BoardDocument();
        Settings.ArchivedSections ??= new Dictionary<string, ArchivedSection>();
        Settings.History ??= new List<HomeworkHistoryEntry>();
        Settings.ImportedFonts ??= new List<ImportedFont>();
        Settings.Board.Normalize();
        Settings.Board.Title = "本周家庭作业";
        Settings.Board.FontFamily = string.IsNullOrWhiteSpace(Settings.Board.FontFamily)
            ? "Microsoft YaHei UI"
            : Settings.Board.FontFamily;
        Settings.UiTheme = string.IsNullOrWhiteSpace(Settings.UiTheme) ? "glass" : Settings.UiTheme;
        Settings.Language = string.IsNullOrWhiteSpace(Settings.Language) ? "zh-CN" : Settings.Language;
        Localization.Language = Settings.Language;

        if (Settings.Board.PeriodStart == default)
        {
            Settings.Board.ResetPeriodToCurrentWeek();
        }

        if (Settings.Board.PeriodEnd < Settings.Board.PeriodStart)
        {
            Settings.Board.PeriodEnd = Settings.Board.PeriodStart.AddDays(6);
        }

        if (Settings.Board.Sections.Count > 0)
        {
            Settings.IsBoardLocked = true;
        }
        else if (Settings.IsBoardLocked)
        {
            Settings.IsBoardLocked = false;
        }

        foreach (var section in Settings.Board.Sections)
        {
            section.Items ??= new List<HomeworkItem>();
            if (string.IsNullOrWhiteSpace(section.SubjectId))
            {
                var subject = Settings.FindSubjectByName(section.SubjectName);
                section.SubjectId = subject?.Id ?? Guid.NewGuid().ToString("N");
            }

            if (string.IsNullOrWhiteSpace(section.SubjectName))
            {
                section.SubjectName = Settings.FindSubject(section.SubjectId)?.Name ?? "学科";
            }

            if (section.Items.Count == 0)
            {
                section.Items.Add(new HomeworkItem());
            }
        }

        Settings.DefaultFontFamily = string.IsNullOrWhiteSpace(Settings.DefaultFontFamily)
            ? "Microsoft YaHei UI"
            : Settings.DefaultFontFamily;
    }

    private void RegisterImportedFonts()
    {
        foreach (var font in Settings.ImportedFonts)
        {
            if (File.Exists(font.FilePath))
            {
                FontProvider.RegisterCustomFont(new FontOption(
                    string.IsNullOrWhiteSpace(font.FamilyName) ? font.DisplayName : font.FamilyName,
                    font.DisplayName,
                    font.FilePath));
            }
        }
    }

    private void ApplyWeeklyRollover()
    {
        if (!Settings.AutoWeeklyRollover)
        {
            return;
        }

        var currentWeek = BoardDocument.StartOfCurrentWeek();
        if (Settings.Board.Sections.Count == 0)
        {
            return;
        }

        if (Settings.Board.PeriodEnd.Date >= currentWeek.Date)
        {
            return;
        }

        var archived = ArchiveCurrentBoard("自动进入新的一周");
        StartFreshWeek(preserveSubjects: true);
        WeeklyRolloverNotice = archived
            ? "已进入新的一周：上周作业已保存到历史，固定项目已自动带入。"
            : "已进入新的一周：固定项目已自动带入。";
    }

    public void StartNewWeekManually()
    {
        if (Settings.Board.Sections.Count == 0)
        {
            return;
        }

        var archived = ArchiveCurrentBoard("手动开始新的一周");
        StartFreshWeek(preserveSubjects: true);
        WeeklyRolloverNotice = archived
            ? "新的一周已开始，上一周内容已保存到历史。"
            : "新的一周已开始。";
        Save();
    }

    private bool ArchiveCurrentBoard(string note)
    {
        var contentCount = Settings.Board.ContentSections.Sum(s => s.Items.Count(i => !string.IsNullOrWhiteSpace(i.Text)));
        if (contentCount == 0 && Settings.Board.Attachments.Count == 0)
        {
            return false;
        }

        var snapshot = Settings.Board.DeepClone();
        Settings.History.Insert(0, new HomeworkHistoryEntry
        {
            PeriodStart = snapshot.PeriodStart,
            PeriodEnd = snapshot.PeriodEnd,
            GeneratedAt = DateTime.Now,
            Exported = false,
            SubjectNames = snapshot.ContentSections.Select(s => s.SubjectName).ToList(),
            ItemCount = contentCount,
            Snapshot = snapshot,
        });

        Save();
        return true;
    }

    private void StartFreshWeek(bool preserveSubjects)
    {
        var old = Settings.Board;
        var board = new BoardDocument
        {
            Title = "本周家庭作业",
            TitleColor = old.TitleColor,
            DetailColor = old.DetailColor,
            FontFamily = old.FontFamily,
            FontFilePath = old.FontFilePath,
            AllowTwoPages = old.AllowTwoPages,
            ExportAttachments = old.ExportAttachments,
            Background = old.Background.Clone(),
            PeriodStart = BoardDocument.StartOfCurrentWeek(),
            PeriodEnd = BoardDocument.StartOfCurrentWeek().AddDays(6),
        };

        if (preserveSubjects)
        {
            foreach (var oldSection in old.Sections)
            {
                var subject = Settings.FindSubject(oldSection.SubjectId);
                var section = new SubjectSection
                {
                    SubjectId = oldSection.SubjectId,
                    SubjectName = subject?.Name ?? oldSection.SubjectName,
                    TitleColorOverride = oldSection.TitleColorOverride,
                    DetailColorOverride = oldSection.DetailColorOverride,
                };
                AddFixedItems(section, subject);
                board.Sections.Add(section);
            }
        }

        Settings.Board = board;
        Settings.IsBoardLocked = board.Sections.Count > 0;
    }

    private static void AddFixedItems(SubjectSection section, SubjectDefinition? subject)
    {
        if (subject != null)
        {
            foreach (var text in subject.FixedItems.Where(t => !string.IsNullOrWhiteSpace(t)))
            {
                section.Items.Add(new HomeworkItem
                {
                    Text = text.Trim(),
                    IsFixed = true,
                });
            }
        }

        section.Items.Add(new HomeworkItem());
    }

    public SubjectDefinition AddSubject(string name, string accent, string category = "other")
    {
        var subject = new SubjectDefinition
        {
            Name = name.Trim(),
            Accent = accent,
            Category = string.IsNullOrWhiteSpace(category) ? "other" : category,
            ShowOnHome = true,
            IsBuiltIn = false,
            SortOrder = Settings.Subjects.Count,
        };
        Settings.Subjects.Add(subject);
        Save();
        return subject;
    }

    public void UpdateFixedItems(SubjectDefinition subject, IEnumerable<string> items)
    {
        subject.FixedItems = items
            .Select(t => (t ?? "").Trim())
            .Where(t => t.Length > 0)
            .Distinct()
            .ToList();
        Save();
    }

    public bool RemoveSubject(SubjectDefinition subject)
    {
        if (Settings.Subjects.Count <= 1)
        {
            return false;
        }

        var section = Settings.Board.Sections.FirstOrDefault(s => s.SubjectId == subject.Id);
        if (section != null)
        {
            Archive(section);
        }

        Settings.Subjects.Remove(subject);
        for (var i = 0; i < Settings.Subjects.Count; i++)
        {
            Settings.Subjects[i].SortOrder = i;
        }

        if (Settings.Board.Sections.Count == 0)
        {
            Settings.IsBoardLocked = false;
        }

        Save();
        return true;
    }

    public SubjectSection AddSection(SubjectDefinition subject)
    {
        var existing = Settings.Board.Sections.FirstOrDefault(s => s.SubjectId == subject.Id);
        if (existing != null)
        {
            return existing;
        }

        SubjectSection section;
        if (Settings.ArchivedSections.TryGetValue(subject.Id, out var archived))
        {
            section = archived.Section;
            Settings.ArchivedSections.Remove(subject.Id);
            section.SubjectName = subject.Name;
        }
        else
        {
            section = new SubjectSection
            {
                SubjectId = subject.Id,
                SubjectName = subject.Name,
            };
            AddFixedItems(section, subject);
        }

        if (section.Items.Count == 0)
        {
            section.Items.Add(new HomeworkItem());
        }

        Settings.Board.Sections.Add(section);
        Settings.IsBoardLocked = true;
        Save();
        return section;
    }

    public void RemoveSection(SubjectSection section)
    {
        Archive(section);
        if (Settings.Board.Sections.Count == 0)
        {
            Settings.IsBoardLocked = false;
        }

        Save();
    }

    private void Archive(SubjectSection section)
    {
        Settings.ArchivedSections[section.SubjectId] = new ArchivedSection { Section = section };
        Settings.Board.Sections.Remove(section);
    }

    public AttachmentItem AddAttachment(string sourcePath)
    {
        var extension = Path.GetExtension(sourcePath).ToLowerInvariant();
        if (extension is not (".png" or ".jpg" or ".jpeg" or ".webp" or ".bmp" or ".gif"))
        {
            throw new InvalidDataException("仅支持 PNG、JPG、WEBP、BMP、GIF 图片。");
        }

        var dimensions = ImageLoader.GetDimensions(sourcePath);
        if (dimensions.Width <= 0 || dimensions.Height <= 0)
        {
            throw new InvalidDataException("无法读取这张图片。");
        }

        Directory.CreateDirectory(AttachmentsDirectory);
        var fileName = Guid.NewGuid().ToString("N") + extension;
        var target = Path.Combine(AttachmentsDirectory, fileName);
        File.Copy(sourcePath, target, true);

        var item = new AttachmentItem
        {
            StoredPath = target,
            OriginalName = Path.GetFileName(sourcePath),
            PixelWidth = dimensions.Width,
            PixelHeight = dimensions.Height,
        };
        Settings.Board.Attachments.Add(item);
        Save();
        return item;
    }

    public void RemoveAttachment(AttachmentItem attachment)
    {
        Settings.Board.Attachments.Remove(attachment);
        try
        {
            if (File.Exists(attachment.StoredPath) &&
                attachment.StoredPath.StartsWith(AttachmentsDirectory, StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(attachment.StoredPath);
            }
        }
        catch
        {
            // Orphaned files are harmless.
        }

        Save();
    }

    public ImportedFont ImportFont(string sourcePath)
    {
        var extension = Path.GetExtension(sourcePath).ToLowerInvariant();
        if (extension is not (".ttf" or ".otf" or ".ttc"))
        {
            throw new InvalidDataException("请选择 TTF、OTF 或 TTC 字体文件。");
        }

        SKTypeface? typeface = null;
        try
        {
            typeface = SKTypeface.FromFile(sourcePath);
        }
        catch
        {
            typeface = null;
        }

        if (typeface == null)
        {
            throw new InvalidDataException("这个字体文件无法读取。");
        }

        Directory.CreateDirectory(FontsDirectory);
        var fileName = Guid.NewGuid().ToString("N") + extension;
        var target = Path.Combine(FontsDirectory, fileName);
        File.Copy(sourcePath, target, true);

        var display = typeface.FamilyName;
        if (string.IsNullOrWhiteSpace(display))
        {
            display = Path.GetFileNameWithoutExtension(sourcePath);
        }

        var imported = new ImportedFont
        {
            DisplayName = display,
            FamilyName = display,
            FilePath = target,
        };
        Settings.ImportedFonts.Add(imported);
        FontProvider.RegisterCustomFont(new FontOption(imported.FamilyName, imported.DisplayName, imported.FilePath));

        Board.FontFamily = imported.FamilyName;
        Board.FontFilePath = imported.FilePath;
        Settings.DefaultFontFamily = imported.FamilyName;
        Settings.DefaultFontFilePath = imported.FilePath;
        Save();
        return imported;
    }

    public void UseFont(FontOption option)
    {
        Board.FontFamily = option.Family;
        Board.FontFilePath = option.FilePath;
        Settings.DefaultFontFamily = option.Family;
        Settings.DefaultFontFilePath = option.FilePath;
        Save();
    }

    public void SetPeriod(DateTime start, DateTime end)
    {
        if (end < start)
        {
            (start, end) = (end, start);
        }

        Board.PeriodStart = start.Date;
        Board.PeriodEnd = end.Date;
        Save();
    }

    public void SetPeriodPreset(bool nextWeek)
    {
        var start = BoardDocument.StartOfCurrentWeek();
        if (nextWeek)
        {
            start = start.AddDays(7);
        }

        SetPeriod(start, start.AddDays(6));
    }

    public void SetUiTheme(string theme)
    {
        Settings.UiTheme = theme;
        Save();
    }

    public void SetLanguage(string language)
    {
        Settings.Language = string.Equals(language, "en-US", StringComparison.OrdinalIgnoreCase) ? "en-US" : "zh-CN";
        Localization.Language = Settings.Language;
        Save();
    }

    public void SetShowOnHome(SubjectDefinition subject, bool visible)
    {
        subject.ShowOnHome = visible;
        Save();
    }

    public void SetAutoWeeklyRollover(bool enabled)
    {
        Settings.AutoWeeklyRollover = enabled;
        Save();
    }

    public HomeworkHistoryEntry RecordExport(BoardDocument board, IReadOnlyList<string> exportedPaths, string? attachmentPath)
    {
        var entry = new HomeworkHistoryEntry
        {
            PeriodStart = board.PeriodStart,
            PeriodEnd = board.PeriodEnd,
            GeneratedAt = DateTime.Now,
            Exported = true,
            SubjectNames = board.ContentSections.Select(s => s.SubjectName).ToList(),
            ItemCount = board.ContentSections.Sum(s => s.Items.Count(i => !string.IsNullOrWhiteSpace(i.Text))),
            Snapshot = board.DeepClone(),
        };

        var entryDir = Path.Combine(HistoryDirectory, entry.Id);
        try
        {
            Directory.CreateDirectory(entryDir);
            for (var i = 0; i < exportedPaths.Count; i++)
            {
                var source = exportedPaths[i];
                if (!File.Exists(source))
                {
                    continue;
                }

                var target = Path.Combine(entryDir, $"page-{i + 1}.png");
                File.Copy(source, target, true);
                entry.ImagePaths.Add(target);
            }

            if (!string.IsNullOrWhiteSpace(attachmentPath) && File.Exists(attachmentPath))
            {
                var target = Path.Combine(entryDir, "attachments.png");
                File.Copy(attachmentPath, target, true);
                entry.AttachmentImagePath = target;
            }
        }
        catch (Exception ex)
        {
            CrashLog.Write(ex, "RecordExport copy");
            entry.ImagePaths = exportedPaths.Where(File.Exists).ToList();
        }

        Settings.History.Insert(0, entry);
        Save();
        return entry;
    }

    public IReadOnlyList<HomeworkHistoryEntry> GetHistory()
    {
        return Settings.History
            .OrderByDescending(h => h.PeriodStart)
            .ThenByDescending(h => h.GeneratedAt)
            .ToList();
    }

    public void DeleteHistoryEntry(HomeworkHistoryEntry entry)
    {
        Settings.History.Remove(entry);
        try
        {
            var dir = Path.Combine(HistoryDirectory, entry.Id);
            if (Directory.Exists(dir))
            {
                Directory.Delete(dir, true);
            }
        }
        catch
        {
            // Keep the entry removal even if files are locked.
        }

        Save();
    }

    public void ClearHistory()
    {
        Settings.History.Clear();
        try
        {
            if (Directory.Exists(HistoryDirectory))
            {
                Directory.Delete(HistoryDirectory, true);
            }

            Directory.CreateDirectory(HistoryDirectory);
        }
        catch
        {
            // Ignore file locks.
        }

        Save();
    }

    public void LoadBoardFromHistory(HomeworkHistoryEntry entry)
    {
        Settings.Board = entry.Snapshot.DeepClone();
        Settings.Board.Normalize();
        Settings.IsBoardLocked = Settings.Board.Sections.Count > 0;
        Save();
    }

    public void TouchBoard()
    {
        Board.LastEdited = DateTime.Now;
        Save();
    }
}
