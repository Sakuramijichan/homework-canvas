using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using HomeworkCanvas.Controls;
using HomeworkCanvas.Models;
using HomeworkCanvas.Rendering;
using HomeworkCanvas.Services;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Storage.Pickers;
using Windows.UI;
using WinRT.Interop;

namespace HomeworkCanvas.Pages;

public sealed partial class SettingsPage : Page
{
    private readonly AppState _state;
    private List<FontOption> _fontOptions = new();
    private bool _suppress;

    public SettingsPage()
    {
        InitializeComponent();
        _state = App.Instance.State;
        Loaded += (_, _) => Localization.Apply(this);
        NewSubjectColor.SelectedColor = Color.FromArgb(255, 56, 189, 248);
    }

    private MainWindow Main => App.Instance.MainWindow!;

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        Reload();
    }

    private void Reload()
    {
        BuildWeekSubjects();
        BuildAllSubjects();
        SyncPeriodUi();
        RefreshFonts();
        DataPathText.Text = "数据目录：" + _state.DataDirectory;

        _suppress = true;
        try
        {
            AutoRolloverToggle.IsOn = _state.Settings.AutoWeeklyRollover;
            ThemeCombo.SelectedIndex = string.Equals(_state.Settings.UiTheme, "performance", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            LanguageCombo.SelectedIndex = Localization.IsEnglish ? 1 : 0;
        }
        finally
        {
            _suppress = false;
        }

        Localization.Apply(this);
    }

    private void BuildWeekSubjects()
    {
        WeekSubjectsPanel.Children.Clear();
        var sections = _state.Board.Sections;

        foreach (var subject in _state.Settings.Subjects.OrderBy(s => s.SortOrder))
        {
            var section = sections.FirstOrDefault(s => s.SubjectId == subject.Id);
            var accent = UiColors.Parse(subject.Accent, Color.FromArgb(255, 34, 211, 238));
            var content = new Grid { ColumnSpacing = 7 };
            content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var dot = new Border
            {
                Width = 9,
                Height = 9,
                CornerRadius = new CornerRadius(5),
                Background = new SolidColorBrush(accent),
                VerticalAlignment = VerticalAlignment.Center,
            };
            Grid.SetColumn(dot, 0);
            content.Children.Add(dot);

            var name = new TextBlock
            {
                Text = section == null
                    ? subject.Name
                    : $"{ColorUtil.NumberToChinese(sections.IndexOf(section) + 1)}. {subject.Name}",
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis,
            };
            Grid.SetColumn(name, 1);
            content.Children.Add(name);

            var count = new TextBlock
            {
                Text = section == null
                    ? ""
                    : section.Items.Count(i => !string.IsNullOrWhiteSpace(i.Text)) + "项",
                FontSize = 10,
                Foreground = (Brush)Application.Current.Resources["AppTextMutedBrush"],
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 6, 0),
            };
            Grid.SetColumn(count, 2);
            content.Children.Add(count);

            var check = new CheckBox
            {
                IsChecked = section != null,
                Tag = subject.Id,
                Content = content,
                Width = 294,
                Height = 46,
                Padding = new Thickness(8, 0, 8, 0),
                Background = new SolidColorBrush(section != null
                    ? Color.FromArgb(24, accent.R, accent.G, accent.B)
                    : Color.FromArgb(10, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(section != null
                    ? Color.FromArgb(70, accent.R, accent.G, accent.B)
                    : Color.FromArgb(22, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
            };
            ToolTipService.SetToolTip(check, section == null ? "加入本周" : "移出本周");
            check.Checked += WeekSubjectToggled;
            check.Unchecked += WeekSubjectToggled;
            WeekSubjectsPanel.Children.Add(check);
        }
    }

    private void BuildAllSubjects()
    {
        AllSubjectsPanel.Children.Clear();
        foreach (var subject in _state.Settings.Subjects.OrderBy(s => s.SortOrder))
        {
            var accent = UiColors.Parse(subject.Accent, Color.FromArgb(255, 34, 211, 238));
            var inBoard = _state.Board.Sections.Any(s => s.SubjectId == subject.Id);

            var row = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(9, 255, 255, 255)),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(10, 6, 6, 6),
            };
            var grid = new Grid { ColumnSpacing = 9 };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var dot = new Border
            {
                Width = 9,
                Height = 9,
                CornerRadius = new CornerRadius(5),
                Background = new SolidColorBrush(accent),
                VerticalAlignment = VerticalAlignment.Center,
            };
            Grid.SetColumn(dot, 0);
            grid.Children.Add(dot);

            var namePanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                VerticalAlignment = VerticalAlignment.Center,
            };
            namePanel.Children.Add(new TextBlock
            {
                Text = subject.Name,
                FontSize = 13,
                VerticalAlignment = VerticalAlignment.Center,
            });
            if (inBoard)
            {
                namePanel.Children.Add(new Border
                {
                    Background = new SolidColorBrush(Color.FromArgb(30, accent.R, accent.G, accent.B)),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(7, 2, 7, 2),
                    Child = new TextBlock
                    {
                        Text = "本周",
                        FontSize = 9.5,
                        Foreground = new SolidColorBrush(accent),
                    },
                });
            }

            Grid.SetColumn(namePanel, 1);
            grid.Children.Add(namePanel);

            var categoryLabel = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(7, 2, 7, 2),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 4, 0),
                Child = new TextBlock
                {
                    Text = SubjectCategoryCatalog.Label(subject.Category),
                    FontSize = 9.5,
                    Foreground = (Brush)Application.Current.Resources["AppTextSecondaryBrush"],
                },
            };
            Grid.SetColumn(categoryLabel, 2);
            grid.Children.Add(categoryLabel);

            var fixedCount = subject.FixedItems?.Count ?? 0;
            var homeCheck = new CheckBox
            {
                Content = "主页",
                IsChecked = subject.ShowOnHome,
                Tag = subject.Id,
                FontSize = 11,
                MinWidth = 62,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(2, 0, 2, 0),
            };
            ToolTipService.SetToolTip(homeCheck, "是否在首页学科选择中显示");
            homeCheck.Checked += HomeVisibilityToggled;
            homeCheck.Unchecked += HomeVisibilityToggled;
            Grid.SetColumn(homeCheck, 3);
            grid.Children.Add(homeCheck);

            var fixedButton = new Button
            {
                Content = fixedCount == 0 ? "固定项目" : $"固定 {fixedCount}",
                Style = (Style)Application.Current.Resources["GhostButtonStyle"],
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(2, 0, 2, 0),
                MinHeight = 30,
                FontSize = 11,
            };
            ToolTipService.SetToolTip(fixedButton, "设置每周自动带入的固定项目");
            fixedButton.Click += async (_, _) => await EditFixedItemsAsync(subject);
            Grid.SetColumn(fixedButton, 4);
            grid.Children.Add(fixedButton);

            var delete = new Button
            {
                Width = 30,
                Height = 30,
                Padding = new Thickness(0),
                CornerRadius = new CornerRadius(8),
                Background = new SolidColorBrush(Colors.Transparent),
                BorderThickness = new Thickness(0),
                Content = new FontIcon { Glyph = "\uE74D", FontSize = 10.5 },
            };
            ToolTipService.SetToolTip(delete, "删除学科");
            delete.Click += async (_, _) => await DeleteSubjectAsync(subject);
            Grid.SetColumn(delete, 5);
            grid.Children.Add(delete);

            row.Child = grid;
            AllSubjectsPanel.Children.Add(row);
        }
    }

    private void HomeVisibilityToggled(object sender, RoutedEventArgs e)
    {
        if (_suppress || sender is not CheckBox { Tag: string id } check)
        {
            return;
        }

        var subject = _state.Settings.FindSubject(id);
        if (subject != null)
        {
            _state.SetShowOnHome(subject, check.IsChecked == true);
        }
    }

    private void WeekSubjectToggled(object sender, RoutedEventArgs e)
    {
        if (_suppress || sender is not CheckBox { Tag: string subjectId } check)
        {
            return;
        }

        var subject = _state.Settings.FindSubject(subjectId);
        if (subject == null)
        {
            return;
        }

        var section = _state.Board.Sections.FirstOrDefault(s => s.SubjectId == subjectId);
        if (check.IsChecked == true)
        {
            if (section == null)
            {
                _state.AddSection(subject);
            }
        }
        else if (section != null)
        {
            _state.RemoveSection(section);
        }

        Reload();
    }

    private async void AddSubjectButton_Click(object sender, RoutedEventArgs e)
    {
        var name = NewSubjectNameBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            await ShowDialogAsync("需要名称", "请先输入学科名称。");
            return;
        }

        if (_state.Settings.FindSubjectByName(name) != null)
        {
            await ShowDialogAsync("学科已存在", "已经有同名的学科了。");
            return;
        }

        var color = NewSubjectColor.SelectedColor ?? Color.FromArgb(255, 56, 189, 248);
        var category = (NewSubjectCategory.SelectedItem as ComboBoxItem)?.Tag as string ?? "other";
        _state.AddSubject(name, UiColors.ToHex(color), category);
        NewSubjectNameBox.Text = "";
        Reload();
    }

    private async System.Threading.Tasks.Task EditFixedItemsAsync(SubjectDefinition subject)
    {
        var boxes = new List<TextBox>();
        var rows = new StackPanel { Spacing = 8 };
        var scroll = new ScrollViewer
        {
            MaxHeight = 300,
            Content = rows,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        };

        void AddRow(string text)
        {
            var row = new Grid { ColumnSpacing = 8 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var box = new TextBox
            {
                Text = text,
                PlaceholderText = "例如：阅读打卡 20 分钟",
                HorizontalAlignment = HorizontalAlignment.Stretch,
            };
            boxes.Add(box);
            Grid.SetColumn(box, 0);
            row.Children.Add(box);

            var remove = new Button
            {
                Width = 34,
                Height = 34,
                Padding = new Thickness(0),
                CornerRadius = new CornerRadius(9),
                Background = new SolidColorBrush(Colors.Transparent),
                BorderThickness = new Thickness(0),
                Content = new FontIcon { Glyph = "\uE74D", FontSize = 11 },
            };
            ToolTipService.SetToolTip(remove, "删除这一项");
            remove.Click += (_, _) =>
            {
                boxes.Remove(box);
                rows.Children.Remove(row);
            };
            Grid.SetColumn(remove, 1);
            row.Children.Add(remove);

            rows.Children.Add(row);
        }

        foreach (var item in subject.FixedItems ?? new List<string>())
        {
            AddRow(item);
        }

        if (boxes.Count == 0)
        {
            AddRow("");
        }

        var add = new Button
        {
            Content = "＋ 添加固定项目",
            Style = (Style)Application.Current.Resources["SecondaryButtonStyle"],
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Margin = new Thickness(0, 4, 0, 0),
        };
        add.Click += (_, _) => AddRow("");

        var content = new StackPanel
        {
            Width = 440,
            Spacing = 10,
        };
        content.Children.Add(new TextBlock
        {
            Text = "这些项目会在每周新建作业时自动加入对应学科，本周内仍可单独修改。",
            Style = (Style)Application.Current.Resources["HintTextStyle"],
        });
        content.Children.Add(scroll);
        content.Children.Add(add);

        Localization.Apply(content);
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = Localization.Translate($"固定项目 · {subject.Name}"),
            Content = content,
            PrimaryButtonText = Localization.T("保存"),
            CloseButtonText = Localization.T("取消"),
            DefaultButton = ContentDialogButton.Primary,
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            _state.UpdateFixedItems(subject, boxes.Select(b => b.Text));
            Reload();
        }
    }

    private void LanguageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppress || LanguageCombo.SelectedItem is not ComboBoxItem item)
        {
            return;
        }

        var language = item.Tag as string ?? "zh-CN";
        _state.SetLanguage(language);
        Main.ReloadForLanguage();
    }

    private void ThemeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppress || ThemeCombo.SelectedItem is not ComboBoxItem item)
        {
            return;
        }

        var theme = item.Tag as string ?? "glass";
        _state.SetUiTheme(theme);
        Main.ApplyUiTheme();
    }

    private void AutoRolloverToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_suppress)
        {
            return;
        }

        _state.SetAutoWeeklyRollover(AutoRolloverToggle.IsOn);
    }

    private async void StartNewWeekButton_Click(object sender, RoutedEventArgs e)
    {
        if (_state.Board.Sections.Count == 0)
        {
            await ShowDialogAsync("还没有本周学科", "请先选择本周学科，再开始新的一周。");
            return;
        }

        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = Localization.T("手动开始新的一周？"),
            Content = new TextBlock
            {
                Text = Localization.T("当前内容会保存到历史作业，然后按固定项目重新生成本周作业。"),
                TextWrapping = TextWrapping.Wrap,
            },
            PrimaryButtonText = Localization.T("开始新周"),
            CloseButtonText = Localization.T("取消"),
            DefaultButton = ContentDialogButton.Close,
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            _state.StartNewWeekManually();
            Main.GoToStart();
        }
    }

    private async Task DeleteSubjectAsync(SubjectDefinition subject)
    {
        if (_state.Settings.Subjects.Count <= 1)
        {
            await ShowDialogAsync("至少保留一个学科", "请先添加其他学科，再删除最后一个学科。");
            return;
        }

        var inBoard = _state.Board.Sections.Any(s => s.SubjectId == subject.Id);
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = Localization.Translate($"删除「{subject.Name}」？"),
            Content = new TextBlock
            {
                Text = Localization.T(inBoard
                    ? "该学科会从本周作业中移除。已经填写的内容会暂存，重新添加同名类别时不会自动恢复，请确认后再删除。"
                    : "删除后，开始页将不再显示这个学科。"),
                TextWrapping = TextWrapping.Wrap,
            },
            PrimaryButtonText = Localization.T("删除"),
            CloseButtonText = Localization.T("取消"),
            DefaultButton = ContentDialogButton.Close,
        };

        if (await dialog.ShowAsync() != ContentDialogResult.Primary)
        {
            return;
        }

        _state.RemoveSubject(subject);
        Reload();
    }

    private void SyncPeriodUi()
    {
        _suppress = true;
        try
        {
            StartDatePicker.Date = new DateTimeOffset(_state.Board.PeriodStart);
            EndDatePicker.Date = new DateTimeOffset(_state.Board.PeriodEnd);
            PeriodSummary.Text = ColorUtil.FormatPeriod(_state.Board.PeriodStart, _state.Board.PeriodEnd) +
                                 "  ·  生成时显示在图片右上角";
        }
        finally
        {
            _suppress = false;
        }
    }

    private void StartDatePicker_DateChanged(object sender, DatePickerValueChangedEventArgs e)
    {
        if (_suppress)
        {
            return;
        }

        var start = e.NewDate.Date;
        var end = _state.Board.PeriodEnd.Date;
        if (end < start)
        {
            end = start;
        }

        _state.SetPeriod(start, end);
        SyncPeriodUi();
    }

    private void EndDatePicker_DateChanged(object sender, DatePickerValueChangedEventArgs e)
    {
        if (_suppress)
        {
            return;
        }

        var start = _state.Board.PeriodStart.Date;
        var end = e.NewDate.Date;
        if (end < start)
        {
            end = start;
        }

        _state.SetPeriod(start, end);
        SyncPeriodUi();
    }

    private void ThisWeekButton_Click(object sender, RoutedEventArgs e)
    {
        _state.SetPeriodPreset(false);
        SyncPeriodUi();
    }

    private void NextWeekButton_Click(object sender, RoutedEventArgs e)
    {
        _state.SetPeriodPreset(true);
        SyncPeriodUi();
    }

    private void ResetPeriodButton_Click(object sender, RoutedEventArgs e)
    {
        _state.SetPeriodPreset(false);
        SyncPeriodUi();
    }

    private void RefreshFonts()
    {
        _fontOptions = FontProvider.GetSystemFonts()
            .Select(f => Localization.IsEnglish && f.FilePath == null ? f with { DisplayName = f.Family } : f)
            .ToList();
        var current = _fontOptions.FirstOrDefault(f =>
            string.Equals(f.Family, _state.Board.FontFamily, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(f.FilePath, _state.Board.FontFilePath, StringComparison.OrdinalIgnoreCase))
            ?? _fontOptions.FirstOrDefault(f =>
                string.Equals(f.Family, _state.Board.FontFamily, StringComparison.OrdinalIgnoreCase));

        if (current == null && !string.IsNullOrWhiteSpace(_state.Board.FontFilePath))
        {
            current = new FontOption(
                _state.Board.FontFamily,
                Path.GetFileNameWithoutExtension(_state.Board.FontFilePath),
                _state.Board.FontFilePath);
            _fontOptions.Insert(0, current);
        }

        _suppress = true;
        try
        {
            FontCombo.ItemsSource = _fontOptions;
            FontCombo.SelectedItem = current ?? _fontOptions.FirstOrDefault();
        }
        finally
        {
            _suppress = false;
        }
    }

    private void FontCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppress || FontCombo.SelectedItem is not FontOption option)
        {
            return;
        }

        _state.UseFont(option);
    }

    private async void ImportFontButton_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker
        {
            SuggestedStartLocation = PickerLocationId.Downloads,
            ViewMode = PickerViewMode.List,
        };
        picker.FileTypeFilter.Add(".ttf");
        picker.FileTypeFilter.Add(".otf");
        picker.FileTypeFilter.Add(".ttc");
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(Main));
        var file = await picker.PickSingleFileAsync();
        if (file == null)
        {
            return;
        }

        try
        {
            _state.ImportFont(file.Path);
            RefreshFonts();
        }
        catch (Exception ex)
        {
            await ShowDialogAsync("无法导入字体", ex.Message);
        }
    }

    private void OpenDataFolderButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{_state.DataDirectory}\"")
            {
                UseShellExecute = true,
            });
        }
        catch
        {
            // Ignore shell failures.
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        _state.Save();
        Main.GoToStart();
    }

    private async Task ShowDialogAsync(string title, string content)
    {
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = Localization.T(title),
            Content = new TextBlock { Text = Localization.T(content), TextWrapping = TextWrapping.Wrap },
            CloseButtonText = Localization.T("知道了"),
        };
        await dialog.ShowAsync();
    }
}
