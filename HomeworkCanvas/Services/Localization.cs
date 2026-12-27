using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace HomeworkCanvas.Services;

/// <summary>
/// Lightweight in-app localization. Chinese is the source language; English is
/// applied by walking the visual tree, so both XAML literals and runtime-built
/// controls can be translated without duplicating every page.
/// </summary>
public static class Localization
{
    public static string Language { get; set; } = "zh-CN";
    public static bool IsEnglish => Language.StartsWith("en", StringComparison.OrdinalIgnoreCase);

    private static readonly Dictionary<string, string> En = new(StringComparer.Ordinal)
    {
        // Navigation, window and common actions
        ["作业画板"] = "Homework Canvas",
        ["首页"] = "Home",
        ["编辑"] = "Edit",
        ["历史"] = "History",
        ["历史作业"] = "History",
        ["设置"] = "Settings",
        ["新周"] = "New week",
        ["返回"] = "Back",
        ["返回首页"] = "Back to home",
        ["保存"] = "Save",
        ["取消"] = "Cancel",
        ["删除"] = "Delete",
        ["删除记录"] = "Delete record",
        ["知道了"] = "Got it",
        ["完成"] = "Done",
        ["应用"] = "Apply",
        ["开始新周"] = "Start week",
        ["载入"] = "Load",
        ["载入编辑"] = "Load into editor",
        ["打开图片"] = "Open image",
        ["打开文件夹"] = "Open folder",
        ["清空"] = "Clear",
        ["上移"] = "Move up",
        ["下移"] = "Move down",
        ["上移分区"] = "Move section up",
        ["下移分区"] = "Move section down",
        ["删除学科"] = "Delete subject",
        ["删除这一项"] = "Delete this item",
        ["单独设置这条作业的颜色"] = "Set a custom color for this task",
        ["设置每周自动带入的固定项目"] = "Set tasks that are added automatically every week",
        ["是否在首页学科选择中显示"] = "Show this subject in the home picker",
        ["加入本周"] = "Add to this week",
        ["移出本周"] = "Remove from this week",
        ["管理"] = "Manage",
        ["添加一条作业"] = "Add a task",
        ["添加图片"] = "Add images",
        ["添加学科"] = "Add subject",
        ["导入字体"] = "Import font",
        ["导入字体文件"] = "Import font file",
        ["导出 4K 图片"] = "Export 4K image",
        ["开始制作"] = "Start creating",
        ["开始新的一周"] = "Start a new week",
        ["开始编辑本周"] = "Start this week's board",
        ["继续编辑本周作业"] = "Continue editing this week's board",
        ["手动开始新一周"] = "Start a new week manually",
        ["打开数据文件夹"] = "Open data folder",
        ["恢复本周日期"] = "Reset to this week",
        ["清空历史"] = "Clear history",
        ["管理本周学科"] = "Manage this week's subjects",
        ["应用到全部"] = "Apply to all",
        ["固定项目"] = "Fixed items",
        ["开始新的一周？"] = "Start a new week?",
        ["手动开始新的一周？"] = "Start a new week manually?",
        ["清空全部历史？"] = "Clear all history?",
        ["删除这条历史记录？"] = "Delete this history record?",
        ["载入这一周的作业？"] = "Load this week's homework?",
        ["还没有历史作业"] = "No history yet",
        ["还没有附件"] = "No attachments yet",
        ["还没有本周学科"] = "No subjects for this week",
        ["还没有作业内容"] = "No homework content yet",
        ["暂无记录"] = "No records",
        ["暂无附件"] = "No attachments",
        ["未选择学科"] = "No subject selected",
        ["这个分区还没有作业内容"] = "No tasks in this section yet",

        // Main pages
        ["本周家庭作业"] = "Weekly Homework",
        ["编辑作业"] = "Edit homework",
        ["选择本周学科"] = "Choose this week's subjects",
        ["本周学科"] = "This week's subjects",
        ["本周学科已固定"] = "This week's subjects are locked",
        ["把本周的作业，排成一张图。"] = "Turn this week's homework into one poster.",
        ["本周的作业，已经排好了。"] = "This week's homework is ready.",
        ["开始安排这一周。"] = "Start planning this week.",
        ["选好本周学科，逐条填写作业内容，一键生成 3840 × 2160 的清晰大图。"] =
            "Choose this week's subjects, add each task, and export a crisp 3840 × 2160 poster in one click.",
        ["可以多选。确认后会在编辑页按顺序编号，之后可在设置中调整。"] =
            "Select one or more. They will be numbered in the editor and can be adjusted later in Settings.",
        ["学科可在设置里随时添加、删除或调整本周范围。"] =
            "Add, remove, or change this week's subjects anytime in Settings.",
        ["选好学科后即可开始编辑"] = "Select subjects to start editing",
        ["生成分辨率固定为 3840 × 2160"] = "Output resolution is fixed at 3840 × 2160",
        ["需要增删学科时，请前往设置中的「本周学科」。"] =
            "To add or remove subjects, go to “This week's subjects” in Settings.",
        ["首页还没有显示任何学科"] = "No subjects are shown on the home page",
        ["请到设置 → 学科管理中勾选「主页」，或添加新的学科。"] =
            "Go to Settings → Subject management and check “Home”, or add a new subject.",
        ["待添加内容"] = "No content yet",
        ["已选 0 个"] = "0 selected",

        // Subject categories and built-in subjects
        ["主科"] = "Core",
        ["文科"] = "Humanities",
        ["理科"] = "Sciences",
        ["其他"] = "Other",
        ["语文"] = "Chinese",
        ["数学"] = "Math",
        ["英语"] = "English",
        ["物理"] = "Physics",
        ["化学"] = "Chemistry",
        ["生物"] = "Biology",
        ["历史"] = "History",
        ["地理"] = "Geography",
        ["政治"] = "Politics",
        ["科学"] = "Science",
        ["信息技术"] = "IT",
        ["体育"] = "PE",
        ["音乐"] = "Music",
        ["美术"] = "Art",
        ["道德与法治"] = "Ethics & Law",
        ["劳动"] = "Labor",
        ["心理健康"] = "Mental Health",
        ["书法"] = "Calligraphy",
        ["未命名学科"] = "Untitled subject",
        ["学科"] = "Subject",
        ["本周"] = "This week",
        ["主页"] = "Home",

        // Editor
        ["作业内容"] = "Content",
        ["配色与背景"] = "Colors & background",
        ["附件"] = "Attachments",
        ["点击切换分区"] = "Click to switch sections",
        ["分区顺序决定图片中的编号"] = "Section order determines numbering in the image",
        ["当前分区配色"] = "Current section colors",
        ["生成字体"] = "Generation font",
        ["字体只影响生成的图片，支持导入 TTF / OTF / TTC。"] =
            "Fonts affect generated images only. Import TTF / OTF / TTC files.",
        ["统一配色"] = "Global colors",
        ["没有单独设置的分区会跟随这里的颜色。"] =
            "Sections without an override follow these colors.",
        ["每条作业还可以在「作业内容」里单独换色。"] =
            "Each task can also use its own color in Content.",
        ["背景风格"] = "Background style",
        ["纯色"] = "Solid",
        ["渐变"] = "Gradient",
        ["玻璃"] = "Glass",
        ["亚克力"] = "Acrylic",
        ["内容较多时自动分两页"] = "Auto two-page layout for long content",
        ["开启后，超出单页容量会自动排为两页"] = "On: content beyond one page is split into two pages",
        ["关闭后，会尽量缩小内容放入一页"] = "Off: shrinks content to fit one page",
        ["导出尺寸固定为 3840 × 2160，两页会同时导出。"] =
            "Output is fixed at 3840 × 2160; both pages are exported together.",
        ["每条作业会成为一个独立色块，宽度随内容自动变化；编号会自动生成。"] =
            "Each task becomes a colored card whose width adapts to its text; numbering is automatic.",
        ["实时预览"] = "Live preview",
        ["预览为缩放效果，导出为 3840 × 2160 PNG。"] = "Preview is scaled; export is a 3840 × 2160 PNG.",
        ["添加作业内容后显示预览"] = "Add homework content to see the preview",
        ["正在生成 4K 图片…"] = "Generating 4K image…",
        ["例如：教材 P36 第 1—8 题"] = "e.g. Textbook P36, questions 1–8",
        ["例如：阅读打卡 20 分钟"] = "e.g. Read for 20 minutes",
        ["自动"] = "Auto",
        ["选择颜色"] = "Choose color",
        ["跟随统一颜色"] = "Use global color",
        ["颜色"] = "Color",
        ["标题色"] = "Title",
        ["详情色"] = "Detail",
        ["学科标题"] = "Subject title",
        ["作业详情"] = "Task detail",
        ["背景色 1"] = "Background 1",
        ["背景色 2"] = "Background 2",
        ["标识色"] = "Accent",
        ["主科"] = "Core",

        // Background presets
        ["午夜玻璃"] = "Midnight Glass",
        ["暮光渐变"] = "Twilight Gradient",
        ["海盐亚克力"] = "Sea Salt Acrylic",
        ["暖阳奶油"] = "Warm Cream",
        ["纯净白"] = "Pure White",
        ["深空黑"] = "Deep Space",
        ["樱花渐变"] = "Sakura Gradient",
        ["青柠亚克力"] = "Lime Acrylic",

        // Settings
        ["设置"] = "Settings",
        ["学科、日期周期与生成字体都在这里管理。"] = "Manage subjects, date range, and generation fonts here.",
        ["勾选后，该学科会出现在本周作业图中，并按顺序编号。取消勾选不会删除已填写的内容。"] =
            "Checked subjects appear in this week's board and are numbered in order. Unchecking keeps their content.",
        ["学科管理"] = "Subject management",
        ["这里维护所有可选学科。取消「主页」勾选后，该学科不会出现在首页选择中，但仍保留在学科管理里。"] =
            "Manage every available subject. Unchecking “Home” hides a subject from the home picker while keeping it here.",
        ["新学科名称，例如：编程"] = "New subject name, e.g. Programming",
        ["学科分类"] = "Subject category",
        ["学科标识色"] = "Subject accent color",
        ["生成周期"] = "Generation period",
        ["这里选择的日期范围会显示在生成图片的右上角。编辑页不显示日期设置。"] =
            "This date range appears in the top-right corner of generated images. Date settings are not shown in the editor.",
        ["开始日期"] = "Start date",
        ["结束日期"] = "End date",
        ["本周"] = "This week",
        ["下周"] = "Next week",
        ["每周自动开始新的一周"] = "Automatically start a new week",
        ["跨周打开应用时，会把上一周保存到历史并自动带入固定项目"] =
            "When opened in a new week, archives last week and adds fixed items automatically",
        ["关闭后，需要手动开始新的一周"] = "Off: start a new week manually",
        ["手动开始新一周"] = "Start a new week manually",
        ["界面主题"] = "Interface theme",
        ["界面主题与语言"] = "Interface theme & language",
        ["界面语言"] = "Interface language",
        ["低性能设备建议使用性能模式：关闭透明材质与背景模糊，界面依然完整可用。"] =
            "For low-performance devices: disables transparency and background blur while keeping the full interface.",
        ["玻璃质感（Mica，默认）"] = "Glass (Mica, default)",
        ["性能模式（纯色，无透明效果）"] = "Performance (solid, no transparency)",
        ["只影响生成的图片，应用界面仍使用系统字体。支持导入本地的 TTF / OTF / TTC 字体。"] =
            "Affects generated images only; the app UI keeps the system font. Supports local TTF / OTF / TTC fonts.",
        ["存储与关于"] = "Storage & About",
        ["作业画板 1.0  ·  WinUI 3 / Windows App SDK  ·  输出 3840 × 2160 PNG"] =
            "Homework Canvas 1.0  ·  WinUI 3 / Windows App SDK  ·  Output 3840 × 2160 PNG",
        ["固定项目"] = "Fixed items",
        ["固定项目 · {0}"] = "Fixed items · {0}",
        ["这些项目会在每周新建作业时自动加到对应学科，本周内仍可单独修改。"] =
            "These items are added to the matching subject each week and can still be edited for the current week.",
        ["＋ 添加固定项目"] = "＋ Add fixed item",

        // History
        ["按周期日期倒序排列。导出的作业会连图片一起保存在本地；自动进入新周时，上一周内容也会归档到这里。"] =
            "Sorted by period, newest first. Exported boards are archived locally with their images; rolling into a new week also archives the previous week here.",
        ["导出一次作业，或跨周后自动归档，就会在这里留下记录。"] =
            "Export a board or roll into a new week to create history records here.",
        ["已导出"] = "Exported",
        ["自动归档"] = "Auto-archived",
        ["图片已归档"] = "Image archived",
        ["尚未导出图片"] = "Not exported yet",

        // Fixed items and dialogs
        ["例如：阅读打卡 20 分钟"] = "e.g. Read for 20 minutes",
        ["需要名称"] = "Name required",
        ["请先输入学科名称。"] = "Please enter a subject name.",
        ["学科已存在"] = "Subject already exists",
        ["已经有同名的学科了。"] = "A subject with that name already exists.",
        ["至少保留一个学科"] = "Keep at least one subject",
        ["请先添加其他学科，再删除最后一个学科。"] = "Add another subject before deleting the last one.",
        ["删除后，开始页将不再显示这个学科。"] = "The subject will no longer appear on the home page.",
        ["该学科会从本周作业中移除。已经填写的内容会暂存，重新添加同名类别时不会自动恢复，请确认后再删除。"] =
            "This subject will be removed from this week's board. Its content is archived and will not be restored automatically if you re-add a subject with the same name.",
        ["请先选择本周学科，再开始新的一周。"] = "Choose this week's subjects before starting a new week.",
        ["当前内容会保存到历史作业，然后按固定项目重新生成本周作业。"] =
            "The current board will be saved to History, then a new week's board will be generated from fixed items.",
        ["本周内容会先保存到「历史作业」，然后按固定项目重新生成一份本周作业。"] =
            "This week's content will be saved to History first, then a new board will be generated from fixed items.",
        ["会按固定项目重新生成一份本周作业。"] = "A new board will be generated from fixed items.",
        ["请先添加至少一条作业，再导出图片。"] = "Add at least one task before exporting.",
        ["无法导入字体"] = "Could not import font",
        ["无法读取这张图片。"] = "This image could not be read.",
        ["这个字体文件无法读取。"] = "This font file could not be read.",
        ["请选择 TTF、OTF 或 TTC 字体文件。"] = "Choose a TTF, OTF, or TTC font file.",
        ["仅支持 PNG、JPG、WEBP、BMP、GIF 图片。"] = "Only PNG, JPG, WEBP, BMP, and GIF images are supported.",
        ["部分附件未添加"] = "Some attachments were not added",
        ["导出失败"] = "Export failed",
        ["导出完成"] = "Export complete",
        ["已导出 4K 图片："] = "Exported 4K image:",
        ["导出失败"] = "Export failed",
        ["预览生成失败："] = "Preview failed: ",
        ["还没有本周学科"] = "No subjects for this week",
        ["还没有添加本周作业"] = "No weekly homework added yet",
        ["等待添加本周的作业"] = "Waiting for this week's homework",
        ["还没有添加附件"] = "No attachments added yet",
        ["还没有添加作业内容"] = "No homework content added yet",
        ["回到编辑页，添加学科与内容后即可生成"] = "Return to the editor, add subjects and content, then export.",
        ["在编辑页的「附件」中添加图片，导出时会单独排布成这一页"] =
            "Add images under Attachments in the editor; they will be arranged on this separate page at export.",
        ["与主图同时导出"] = "Exported with the main image",
        ["作业画板  ·  Homework Canvas"] = "Homework Canvas  ·  Weekly homework",
        ["本周事，本周毕"] = "Plan the week. Finish the week.",
        ["今日事，今日毕"] = "Plan the day. Finish the day.",
        ["内容较多，已自动分为两页。"] = "Long content was split into two pages.",
        ["内容较多，已选用更清晰的两页排版。"] = "Long content uses a clearer two-page layout.",
        ["内容非常多，已尽量缩小以放入一页；建议开启两页模式。"] =
            "Very long content was shrunk to fit one page. Consider enabling two pages.",
        ["内容非常多，已按最小字号分为两页，部分内容可能被裁切。"] =
            "Very long content uses two pages at the smallest font; some content may be clipped.",
        ["（续）"] = " (cont.)",
        ["单页 · 3840 × 2160"] = "Single page · 3840 × 2160",
        ["当前编辑页的内容会被这一周的历史记录替换。建议先导出或保留当前内容。"] =
            "The current editor content will be replaced by this history record. Export or keep the current board first.",
        ["记录本身和归档的图片都会从本地删除，无法恢复。"] =
            "The record and its archived images will be deleted from this device. This cannot be undone.",
        ["所有历史记录和归档图片都会从本地删除，无法恢复。"] =
            "All history records and archived images will be deleted from this device. This cannot be undone.",
        ["还没有添加本周作业"] = "No weekly homework added yet",
        ["附件单独成页"] = "Attachments get their own page",
        ["所有附件会按原图比例优化排布，单独生成一张 4K 图片，不混入主图。"] =
            "Attachments are arranged with an optimized aspect-ratio layout on a separate 4K page, never mixed into the main board.",
        ["随主图导出附件页"] = "Export the attachment page with the main image",
        ["支持 PNG、JPG、WEBP、BMP、GIF。附件顺序会影响排布，可用上下按钮调整。"] =
            "PNG, JPG, WEBP, BMP, GIF. Order affects layout; use the arrows to adjust.",
        ["开"] = "On",
        ["关"] = "Off",
    };

    private static readonly Dictionary<string, string> Reverse = new(StringComparer.Ordinal);

    private static readonly List<(Regex Pattern, Func<Match, string> Replacer)> Rules = BuildRules();

    static Localization()
    {
        foreach (var pair in En)
        {
            Reverse[pair.Value] = pair.Key;
        }

        // Keep the brand labels symmetrical when switching languages.
        Reverse["Homework Canvas"] = "作业画板";
        Reverse["Home"] = "首页";
        Reverse["Edit"] = "编辑";
        Reverse["History"] = "历史";
        Reverse["Settings"] = "设置";
        Reverse["New week"] = "新周";
    }

    public static string T(string chinese) => IsEnglish ? Translate(chinese) : chinese;

    public static string Subject(string name) => IsEnglish && En.TryGetValue(name, out var value) ? value : name;

    public static string Translate(string text)
    {
        if (string.IsNullOrEmpty(text) || !IsEnglish)
        {
            return text;
        }

        if (En.TryGetValue(text, out var exact))
        {
            return exact;
        }

        foreach (var (pattern, replacer) in Rules)
        {
            var match = pattern.Match(text);
            if (match.Success)
            {
                var value = replacer(match);
                if (!string.Equals(value, text, StringComparison.Ordinal))
                {
                    return value;
                }
            }
        }

        return text;
    }

    private static string ReverseTranslate(string text)
    {
        if (string.IsNullOrEmpty(text) || IsEnglish)
        {
            return text;
        }

        return Reverse.TryGetValue(text, out var zh) ? zh : text;
    }

    public static void Apply(DependencyObject root)
    {
        if (root == null)
        {
            return;
        }

        ApplyElement(root);
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            Apply(VisualTreeHelper.GetChild(root, i));
        }
    }

    private static string Local(string text) => IsEnglish ? Translate(text) : ReverseTranslate(text);

    private static void ApplyElement(DependencyObject element)
    {
        switch (element)
        {
            case TextBlock textBlock:
                textBlock.Text = Local(textBlock.Text);
                break;
            case TextBox textBox:
                textBox.PlaceholderText = Local(textBox.PlaceholderText);
                break;
            case ContentControl contentControl when contentControl.Content is string content:
                contentControl.Content = Local(content);
                break;
            case TabViewItem tabItem when tabItem.Header is string header:
                tabItem.Header = Local(header);
                break;
            case ToggleSwitch toggle:
                if (toggle.Header is string h) toggle.Header = Local(h);
                if (toggle.OnContent is string on) toggle.OnContent = Local(on);
                if (toggle.OffContent is string off) toggle.OffContent = Local(off);
                break;
            case InfoBar info:
                info.Title = Local(info.Title);
                info.Message = Local(info.Message);
                break;
            case ComboBox combo:
                combo.PlaceholderText = Local(combo.PlaceholderText);
                foreach (var item in combo.Items)
                {
                    if (item is ComboBoxItem comboItem && comboItem.Content is string itemText)
                    {
                        comboItem.Content = Local(itemText);
                    }
                    else if (item is string itemString)
                    {
                        // String items cannot be replaced in place; custom items are translated below.
                    }
                }
                break;
        }

        var tooltip = ToolTipService.GetToolTip(element);
        if (tooltip is string tip)
        {
            var localized = Local(tip);
            if (localized != tip)
            {
                ToolTipService.SetToolTip(element, localized);
            }
        }
    }

    private static List<(Regex, Func<Match, string>)> BuildRules()
    {
        static Regex R(string pattern) => new(pattern, RegexOptions.Compiled | RegexOptions.CultureInvariant);
        static string Tasks(string n) => n == "1" ? "1 task" : $"{n} tasks";
        static string Subjects(string n) => n == "1" ? "1 subject" : $"{n} subjects";
        return new List<(Regex, Func<Match, string>)>
        {
            (R(@"^(\d+) 个学科$"), m => Subjects(m.Groups[1].Value)),
            (R(@"^(\d+) 个学科 · (\d+) 项作业$"), m => $"{Subjects(m.Groups[1].Value)} · {Tasks(m.Groups[2].Value)}"),
            (R(@"^(\d+) 个学科  ·  (\d+) 项作业$"), m => $"{Subjects(m.Groups[1].Value)}  ·  {Tasks(m.Groups[2].Value)}"),
            (R(@"^(\d+) 个学科  ·  (\d+) 项作业  ·  第 (\d+) / (\d+) 页$"), m => $"{Subjects(m.Groups[1].Value)}  ·  {Tasks(m.Groups[2].Value)}  ·  Page {m.Groups[3].Value} / {m.Groups[4].Value}"),
            (R(@"^(\d+) 个学科 · (\d+) 项作业已填写。需要增删学科时，请前往设置中的「本周学科」。$"), m => $"{Subjects(m.Groups[1].Value)} · {Tasks(m.Groups[2].Value)} filled. To add or remove subjects, go to “This week's subjects” in Settings."),
            (R(@"^学科已固定。需要增删学科时，请前往设置中的「本周学科」。$"), _ => "Subjects are locked. To add or remove them, go to “This week's subjects” in Settings."),
            (R(@"^(\d+) 个学科 · (\d+) 项作业  ·  (导出|归档)于 (.+)$"), m => $"{Subjects(m.Groups[1].Value)} · {Tasks(m.Groups[2].Value)}  ·  {(m.Groups[3].Value == "导出" ? "Exported" : "Archived")} {m.Groups[4].Value}"),
            (R(@"^(\d+) 项作业$"), m => Tasks(m.Groups[1].Value)),
            (R(@"^(\d+) 项作业 · 编号自动生成$"), m => $"{Tasks(m.Groups[1].Value)} · auto-numbered"),
            (R(@"^(\d+) 个$"), m => m.Groups[1].Value),
            (R(@"^(\d+)项$"), m => Tasks(m.Groups[1].Value)),
            (R(@"^固定 (\d+)$"), m => $"Fixed {m.Groups[1].Value}"),
            (R(@"^已选 (\d+) 个$"), m => $"{m.Groups[1].Value} selected"),
            (R(@"^开始制作（(\d+) 个学科）$"), m => $"Start ({Subjects(m.Groups[1].Value)})"),
            (R(@"^已选择 (\d+) 个学科，确认后将固定本周范围$"), m => $"{Subjects(m.Groups[1].Value)} selected. Confirm to lock this week's list."),
            (R(@"^共 (\d+) 张附件$"), m => $"{m.Groups[1].Value} attachments"),
            (R(@"^共 (\d+) 张附件  ·  已按原图比例优化排布$"), m => $"{m.Groups[1].Value} attachments  ·  arranged to preserve aspect ratio"),
            (R(@"^共 (\d+) 条$"), m => $"{m.Groups[1].Value} records"),
            (R(@"^已导出 (\d+) 张 4K 图片：$"), m => $"Exported {m.Groups[1].Value} 4K images:"),
            (R(@"^当前第 (\d+) 页，共 (\d+) 页$"), m => $"Page {m.Groups[1].Value} of {m.Groups[2].Value}"),
            (R(@"^第 (\d+) 页  /  共 (\d+) 页$"), m => $"Page {m.Groups[1].Value} / {m.Groups[2].Value}"),
            (R(@"^(\d+) 张附件  ·  已按原图比例优化排布$"), m => $"{m.Groups[1].Value} attachments  ·  arranged to preserve aspect ratio"),
            (R(@"^当前分区配色 · (.+)$"), m => $"Current section colors · {Subject(m.Groups[1].Value)}"),
            (R(@"^固定项目 · (.+)$"), m => $"Fixed items · {Subject(m.Groups[1].Value)}"),
            (R(@"^删除「(.+)」？$"), m => $"Delete “{Subject(m.Groups[1].Value)}”?"),
            (R(@"^([一二三四五六七八九十]+)\. (.+)$"), m => $"{m.Groups[1].Value}. {Subject(m.Groups[2].Value)}"),
            (R(@"^([一二三四五六七八九十]+)、(.+)$"), m => $"{m.Groups[1].Value}. {Subject(m.Groups[2].Value)}"),
            (R(@"^数据目录：(.+)$"), m => $"Data folder: {m.Groups[1].Value}"),
            (R(@"^(.+)  ·  生成时显示在图片右上角$"), m => $"{m.Groups[1].Value}  ·  shown at the top-right of generated images"),
            (R(@"^WEEKLY HOMEWORK  ·  本周家庭作业$"), _ => "WEEKLY HOMEWORK  ·  WEEKLY ASSIGNMENTS"),
            (R(@"^WEEKLY HOMEWORK  ·  附件$"), _ => "WEEKLY HOMEWORK  ·  ATTACHMENTS"),
            (R(@"^本周家庭作业  ·  附件页$"), _ => "Weekly Homework  ·  Attachments"),
            (R(@"^本周家庭作业$"), _ => "Weekly Homework"),
            (R(@"^(\d+)\. (.+)$"), m => $"{m.Groups[1].Value}. {Subject(m.Groups[2].Value)}"),
        };
    }
}
