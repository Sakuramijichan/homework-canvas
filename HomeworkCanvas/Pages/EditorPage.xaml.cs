using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using HomeworkCanvas.Controls;
using HomeworkCanvas.Models;
using HomeworkCanvas.Rendering;
using HomeworkCanvas.Services;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.Storage.Streams;
using Windows.UI;
using Windows.Foundation;
using WinRT.Interop;

namespace HomeworkCanvas.Pages;

public sealed partial class EditorPage : Page
{
    private readonly AppState _state;
    private readonly DispatcherTimer _previewTimer;
    private readonly DispatcherTimer _saveTimer;
    private SubjectSection? _section;
    private BoardLayoutPlan? _plan;
    private List<FontOption> _fontOptions = new();
    private int _previewPage;
    private int _previewVersion;
    private bool _suppress;
    private bool _busy;

    public EditorPage()
    {
        InitializeComponent();
        _state = App.Instance.State;
        Loaded += async (_, _) =>
        {
            Localization.Apply(this);
            await Task.Delay(200);
            Localization.Apply(this);
        };
        EditorTabs.SelectionChanged += async (_, _) =>
        {
            await Task.Delay(220);
            Localization.Apply(this);
        };

        _previewTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(320) };
        _previewTimer.Tick += async (_, _) =>
        {
            _previewTimer.Stop();
            await RefreshPreviewAsync();
        };

        _saveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(650) };
        _saveTimer.Tick += (_, _) =>
        {
            _saveTimer.Stop();
            _state.Save();
        };

        GlobalTitleColor.ColorChanged += (_, color) =>
        {
            if (_suppress || !color.HasValue) return;
            _state.Board.TitleColor = UiColors.ToHex(color.Value);
            OnBoardChanged(lightRefresh: false);
        };
        GlobalDetailColor.ColorChanged += (_, color) =>
        {
            if (_suppress || !color.HasValue) return;
            _state.Board.DetailColor = UiColors.ToHex(color.Value);
            OnBoardChanged(lightRefresh: true);
        };
        SectionTitleColor.ColorChanged += (_, color) =>
        {
            if (_suppress || _section == null) return;
            _section.TitleColorOverride = color.HasValue ? UiColors.ToHex(color.Value) : null;
            OnBoardChanged(lightRefresh: false);
        };
        SectionDetailColor.ColorChanged += (_, color) =>
        {
            if (_suppress || _section == null) return;
            _section.DetailColorOverride = color.HasValue ? UiColors.ToHex(color.Value) : null;
            OnBoardChanged(lightRefresh: true);
        };
        BackgroundColor1.ColorChanged += (_, color) =>
        {
            if (_suppress || !color.HasValue) return;
            _state.Board.Background.Color1 = UiColors.ToHex(color.Value);
            _state.Board.Background.PresetId = "";
            OnBoardChanged(lightRefresh: true);
        };
        BackgroundColor2.ColorChanged += (_, color) =>
        {
            if (_suppress || !color.HasValue) return;
            _state.Board.Background.Color2 = UiColors.ToHex(color.Value);
            _state.Board.Background.PresetId = "";
            OnBoardChanged(lightRefresh: true);
        };
    }

    private MainWindow Main => App.Instance.MainWindow!;

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (_state.Board.Sections.Count == 0)
        {
            Main.GoToStart();
            return;
        }

        _section = e.Parameter is string id
            ? _state.Board.Sections.FirstOrDefault(s => s.Id == id) ?? _state.Board.Sections[0]
            : _state.Board.Sections[0];

        LoadBoard();
    }

    protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        base.OnNavigatedFrom(e);
        _previewTimer.Stop();
        _saveTimer.Stop();
        _state.Save();
    }

    private void LoadBoard()
    {
        foreach (var section in _state.Board.Sections)
        {
            if (section.Items.Count == 0)
            {
                section.Items.Add(new HomeworkItem());
            }
        }

        _suppress = true;
        try
        {
            GlobalTitleColor.SelectedColor = UiColors.Parse(_state.Board.TitleColor, Color.FromArgb(255, 255, 255, 255));
            GlobalDetailColor.SelectedColor = UiColors.Parse(_state.Board.DetailColor, Color.FromArgb(255, 34, 211, 238));
            TwoPagesToggle.IsOn = _state.Board.AllowTwoPages;
            ExportAttachmentsToggle.IsOn = _state.Board.ExportAttachments;
            ModeCombo.SelectedIndex = ModeIndex(_state.Board.Background.Mode);
            BackgroundColor1.SelectedColor = UiColors.Parse(_state.Board.Background.Color1, Color.FromArgb(255, 11, 18, 32));
            BackgroundColor2.SelectedColor = UiColors.Parse(_state.Board.Background.Color2, Color.FromArgb(255, 22, 50, 74));
            RefreshFonts();
            RebuildPresets();
        }
        finally
        {
            _suppress = false;
        }

        RebuildAll();
        Localization.Apply(this);
        SchedulePreview();
    }

    private static int ModeIndex(string mode) => mode switch
    {
        "solid" => 0,
        "gradient" => 1,
        "acrylic" => 3,
        _ => 2,
    };

    private static string ModeFromIndex(int index) => index switch
    {
        0 => "solid",
        1 => "gradient",
        3 => "acrylic",
        _ => "glass",
    };

    private void RebuildAll()
    {
        RebuildSectionChips();
        RebuildSectionUi();
        RebuildAttachments();
        UpdateHeaderSummary();
    }

    private void RebuildSectionChips()
    {
        SectionChips.ItemsSource = null;
        var items = new List<UIElement>();
        var sections = _state.Board.Sections;
        for (var i = 0; i < sections.Count; i++)
        {
            var section = sections[i];
            var subject = _state.Settings.FindSubject(section.SubjectId);
            var accent = UiColors.Parse(subject?.Accent ?? _state.Board.DetailColor, Color.FromArgb(255, 34, 211, 238));
            var selected = ReferenceEquals(section, _section);
            var border = new Border
            {
                CornerRadius = new CornerRadius(10),
                Background = new SolidColorBrush(selected
                    ? Color.FromArgb(36, accent.R, accent.G, accent.B)
                    : Color.FromArgb(16, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(selected
                    ? Color.FromArgb(150, accent.R, accent.G, accent.B)
                    : Color.FromArgb(28, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(9, 6, 10, 6),
            };
            var panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            panel.Children.Add(new TextBlock
            {
                Text = ColorUtil.NumberToChinese(i + 1) + ".",
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(accent),
                VerticalAlignment = VerticalAlignment.Center,
            });
            panel.Children.Add(new TextBlock
            {
                Text = section.SubjectName,
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center,
            });
            border.Child = panel;

            var button = new Button
            {
                Style = (Style)Application.Current.Resources["PlainButtonStyle"],
                Content = border,
                Tag = section.Id,
            };
            button.Click += (_, _) =>
            {
                _section = _state.Board.Sections.FirstOrDefault(s => s.Id == (string)button.Tag) ?? _state.Board.Sections[0];
                RebuildSectionChips();
                RebuildSectionUi();
                SchedulePreview();
            };
            items.Add(button);
        }

        SectionChips.ItemsSource = items;
        Localization.Apply(SectionChips);
    }

    private void RebuildSectionUi()
    {
        if (_section == null)
        {
            CurrentSectionTitle.Text = "未选择学科";
            ItemsPanel.Children.Clear();
            SectionColorPanel.Visibility = Visibility.Collapsed;
            Localization.Apply(this);
            return;
        }

        var index = _state.Board.Sections.IndexOf(_section);
        var count = _section.Items.Count(i => !string.IsNullOrWhiteSpace(i.Text));
        CurrentSectionTitle.Text = $"{ColorUtil.NumberToChinese(index + 1)}. {_section.SubjectName}";
        CurrentSectionHint.Text = count == 0 ? "这个分区还没有作业内容" : $"{count} 项作业 · 编号自动生成";
        MoveUpButton.IsEnabled = index > 0;
        MoveDownButton.IsEnabled = index < _state.Board.Sections.Count - 1;
        SectionColorPanel.Visibility = Visibility.Visible;
        SectionColorHeader.Text = $"当前分区配色 · {_section.SubjectName}";

        _suppress = true;
        try
        {
            SectionTitleColor.SelectedColor = _section.TitleColorOverride != null
                ? UiColors.Parse(_section.TitleColorOverride, Color.FromArgb(255, 255, 255, 255))
                : null;
            SectionDetailColor.SelectedColor = _section.DetailColorOverride != null
                ? UiColors.Parse(_section.DetailColorOverride, Color.FromArgb(255, 34, 211, 238))
                : null;
        }
        finally
        {
            _suppress = false;
        }

        BuildItemRows();
        Localization.Apply(this);
    }

    private void BuildItemRows()
    {
        ItemsPanel.Children.Clear();
        if (_section == null)
        {
            return;
        }

        if (_section.Items.Count == 0)
        {
            _section.Items.Add(new HomeworkItem());
        }

        for (var i = 0; i < _section.Items.Count; i++)
        {
            var item = _section.Items[i];
            var number = i + 1;

            var card = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(12, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(24, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(10, 7, 7, 7),
            };

            var grid = new Grid { ColumnSpacing = 6 };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(34) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var detailColor = UiColors.Parse(
                _state.Board.EffectiveDetailColor(_section, item),
                Color.FromArgb(255, 34, 211, 238));
            var numberText = new TextBlock
            {
                Text = number + ".",
                FontSize = 17,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(detailColor),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            Grid.SetColumn(numberText, 0);
            grid.Children.Add(numberText);

            var textBox = new TextBox
            {
                Text = item.Text,
                PlaceholderText = "例如：教材 P36 第 1—8 题",
                Style = (Style)Application.Current.Resources["ItemTextBoxStyle"],
                VerticalAlignment = VerticalAlignment.Center,
                Tag = item,
            };
            textBox.TextChanged += (_, _) =>
            {
                if (_suppress) return;
                item.Text = textBox.Text;
                UpdateCurrentSectionHint();
                OnBoardChanged(lightRefresh: false);
            };
            Grid.SetColumn(textBox, 1);
            grid.Children.Add(textBox);

            var colorChoice = new ColorChoice
            {
                AllowInherit = true,
                Compact = true,
                SelectedColor = item.ColorOverride != null
                    ? UiColors.Parse(item.ColorOverride, detailColor)
                    : null,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(2, 0, 2, 0),
            };
            ToolTipService.SetToolTip(colorChoice, "单独设置这条作业的颜色");
            colorChoice.ColorChanged += (_, color) =>
            {
                if (_suppress) return;
                item.ColorOverride = color.HasValue ? UiColors.ToHex(color.Value) : null;
                OnBoardChanged(lightRefresh: true);
            };
            Grid.SetColumn(colorChoice, 2);
            grid.Children.Add(colorChoice);

            var delete = new Button
            {
                Width = 34,
                Height = 34,
                Padding = new Thickness(0),
                Background = new SolidColorBrush(Colors.Transparent),
                BorderThickness = new Thickness(0),
                CornerRadius = new CornerRadius(9),
            };
            delete.Content = new FontIcon { Glyph = "\uE74D", FontSize = 12 };
            ToolTipService.SetToolTip(delete, "删除");
            delete.Click += (_, _) =>
            {
                _section.Items.Remove(item);
                if (_section.Items.Count == 0)
                {
                    _section.Items.Add(new HomeworkItem());
                }

                RebuildSectionUi();
                OnBoardChanged(lightRefresh: true);
            };
            Grid.SetColumn(delete, 3);
            grid.Children.Add(delete);

            card.Child = grid;
            ItemsPanel.Children.Add(card);
        }

        Localization.Apply(ItemsPanel);
    }

    private void UpdateCurrentSectionHint()
    {
        if (_section == null)
        {
            return;
        }

        var count = _section.Items.Count(i => !string.IsNullOrWhiteSpace(i.Text));
        CurrentSectionHint.Text = count == 0 ? "这个分区还没有作业内容" : $"{count} 项作业 · 编号自动生成";
        Localization.Apply(CurrentSectionHint);
        UpdateHeaderSummary();
    }

    private void UpdateHeaderSummary()
    {
        var sections = _state.Board.ContentSections;
        var items = sections.Sum(s => s.Items.Count(i => !string.IsNullOrWhiteSpace(i.Text)));
        HeaderSummary.Text = $"{_state.Board.Sections.Count} 个学科 · {items} 项作业";
        Localization.Apply(HeaderSummary);
    }

    private void OnBoardChanged(bool lightRefresh)
    {
        _state.Board.LastEdited = DateTime.Now;
        UpdateHeaderSummary();
        ScheduleSave();
        SchedulePreview();
        if (lightRefresh)
        {
            RebuildSectionChips();
        }
    }

    private void ScheduleSave()
    {
        _saveTimer.Stop();
        _saveTimer.Start();
    }

    private void SchedulePreview()
    {
        _previewTimer.Stop();
        _previewTimer.Start();
    }

    private async Task RefreshPreviewAsync()
    {
        var version = ++_previewVersion;
        var board = _state.Board.DeepClone();
        var requestedPage = _previewPage;

        var contentItems = board.ContentSections.Sum(s => s.Items.Count(i => !string.IsNullOrWhiteSpace(i.Text)));
        if (contentItems == 0)
        {
            PreviewImage.Source = null;
            PreviewEmpty.Visibility = Visibility.Visible;
            PreviewProgress.IsActive = false;
            PageNavPanel.Visibility = Visibility.Collapsed;
            PageIndicator.Text = "1 / 1";
            PreviewPageText.Text = Localization.T("添加内容后显示预览");
            LayoutInfo.IsOpen = false;
            return;
        }

        PreviewEmpty.Visibility = Visibility.Collapsed;
        PreviewProgress.IsActive = true;

        try
        {
            var result = await Task.Run(() =>
            {
                var plan = BoardRenderer.BuildPlan(board);
                var page = Math.Clamp(requestedPage, 0, plan.Pages.Count - 1);
                var bytes = BoardRenderer.RenderPagePng(board, plan, page, 1600);
                return (Plan: plan, Page: page, Bytes: bytes);
            });

            if (version != _previewVersion)
            {
                return;
            }

            _plan = result.Plan;
            _previewPage = result.Page;

            using var stream = new InMemoryRandomAccessStream();
            using (var writer = new DataWriter(stream))
            {
                writer.WriteBytes(result.Bytes);
                await writer.StoreAsync();
                writer.DetachStream();
            }

            stream.Seek(0);
            var bitmap = new BitmapImage();
            await bitmap.SetSourceAsync(stream);
            PreviewImage.Source = bitmap;

            PageNavPanel.Visibility = result.Plan.Pages.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
            PageIndicator.Text = $"{_previewPage + 1} / {result.Plan.Pages.Count}";
            PrevPageButton.IsEnabled = _previewPage > 0;
            NextPageButton.IsEnabled = _previewPage < result.Plan.Pages.Count - 1;
            PreviewPageText.Text = result.Plan.Pages.Count > 1
                ? $"当前第 {_previewPage + 1} 页，共 {result.Plan.Pages.Count} 页"
                : "单页 · 3840 × 2160";

            if (!string.IsNullOrWhiteSpace(result.Plan.Warning))
            {
                LayoutInfo.Message = result.Plan.Warning;
                LayoutInfo.IsOpen = true;
            }
            else
            {
                LayoutInfo.IsOpen = false;
            }

            Localization.Apply(PreviewPageText);
            Localization.Apply(LayoutInfo);
        }
        catch (Exception ex)
        {
            if (version == _previewVersion)
            {
                LayoutInfo.Message = Localization.T("预览生成失败：") + ex.Message;
                LayoutInfo.IsOpen = true;
                PreviewProgress.IsActive = false;
            }
        }
        finally
        {
            if (version == _previewVersion)
            {
                PreviewProgress.IsActive = false;
            }
        }
    }

    private void RefreshFonts()
    {
        _fontOptions = FontProvider.GetSystemFonts()
            .Select(f => Localization.IsEnglish && f.FilePath == null ? f with { DisplayName = f.Family } : f)
            .ToList();
        var current = _fontOptions.FirstOrDefault(f =>
            string.Equals(f.Family, _state.Board.FontFamily, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(f.FilePath, _state.Board.FontFilePath, StringComparison.OrdinalIgnoreCase));
        if (current == null)
        {
            current = _fontOptions.FirstOrDefault(f =>
                string.Equals(f.Family, _state.Board.FontFamily, StringComparison.OrdinalIgnoreCase));
        }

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

    private void RebuildPresets()
    {
        var items = new List<UIElement>();
        foreach (var preset in BackgroundPresets.All)
        {
            var c1 = UiColors.Parse(preset.Color1, Color.FromArgb(255, 11, 18, 32));
            var c2 = UiColors.Parse(preset.Color2, Color.FromArgb(255, 22, 50, 74));
            var selected = string.Equals(_state.Board.Background.PresetId, preset.Id, StringComparison.OrdinalIgnoreCase);

            var border = new Border
            {
                Width = 148,
                Height = 76,
                CornerRadius = new CornerRadius(12),
                BorderBrush = new SolidColorBrush(selected
                    ? Color.FromArgb(230, 34, 211, 238)
                    : Color.FromArgb(35, 255, 255, 255)),
                BorderThickness = new Thickness(selected ? 2 : 1),
                Background = new LinearGradientBrush
                {
                    StartPoint = new Point(0, 0),
                    EndPoint = new Point(1, 1),
                    GradientStops =
                    {
                        new GradientStop { Color = c1, Offset = 0 },
                        new GradientStop { Color = c2, Offset = 1 },
                    },
                },
            };
            border.Child = new TextBlock
            {
                Text = preset.Name,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(UiColors.Luminance(c1) > 0.55
                    ? Color.FromArgb(255, 25, 30, 38)
                    : Color.FromArgb(255, 255, 255, 255)),
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(10, 0, 10, 9),
            };

            var button = new Button
            {
                Style = (Style)Application.Current.Resources["PlainButtonStyle"],
                Content = border,
            };
            button.Click += (_, _) =>
            {
                BackgroundPresets.Apply(_state.Board, preset);
                _state.Board.TitleColor = preset.SuggestedTitle;
                _state.Board.DetailColor = preset.SuggestedDetail;
                _suppress = true;
                try
                {
                    ModeCombo.SelectedIndex = ModeIndex(_state.Board.Background.Mode);
                    BackgroundColor1.SelectedColor = UiColors.Parse(preset.Color1, Color.FromArgb(255, 11, 18, 32));
                    BackgroundColor2.SelectedColor = UiColors.Parse(preset.Color2, Color.FromArgb(255, 22, 50, 74));
                    GlobalTitleColor.SelectedColor = UiColors.Parse(preset.SuggestedTitle, Color.FromArgb(255, 255, 255, 255));
                    GlobalDetailColor.SelectedColor = UiColors.Parse(preset.SuggestedDetail, Color.FromArgb(255, 34, 211, 238));
                }
                finally
                {
                    _suppress = false;
                }

                RebuildPresets();
                RebuildSectionChips();
                RebuildSectionUi();
                OnBoardChanged(lightRefresh: false);
            };
            items.Add(button);
        }

        PresetItems.ItemsSource = items;
        Localization.Apply(PresetItems);
    }

    private void BuildAttachments()
    {
        AttachmentItems.ItemsSource = null;
        var items = new List<UIElement>();
        var attachments = _state.Board.Attachments;
        AttachmentCountText.Text = attachments.Count == 0 ? "还没有附件" : $"共 {attachments.Count} 张附件";

        for (var i = 0; i < attachments.Count; i++)
        {
            var attachment = attachments[i];
            var card = new Border
            {
                Width = 204,
                Background = new SolidColorBrush(Color.FromArgb(14, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(8),
            };

            var stack = new StackPanel { Spacing = 7 };
            var thumbBorder = new Border
            {
                Height = 104,
                CornerRadius = new CornerRadius(10),
                Background = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
            };
            if (File.Exists(attachment.StoredPath))
            {
                thumbBorder.Child = new Image
                {
                    Source = new BitmapImage
                    {
                        DecodePixelWidth = 420,
                        UriSource = new Uri(attachment.StoredPath),
                    },
                    Stretch = Stretch.UniformToFill,
                };
            }
            stack.Children.Add(thumbBorder);

            stack.Children.Add(new TextBlock
            {
                Text = attachment.OriginalName,
                FontSize = 11.5,
                TextTrimming = TextTrimming.CharacterEllipsis,
                MaxLines = 1,
            });

            var footer = new Grid();
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            footer.Children.Add(new TextBlock
            {
                Text = $"{attachment.PixelWidth} × {attachment.PixelHeight}",
                FontSize = 10,
                Foreground = (Brush)Application.Current.Resources["AppTextMutedBrush"],
                VerticalAlignment = VerticalAlignment.Center,
            });

            var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 1 };
            actions.Children.Add(MakeMiniButton("\uE70E", "上移", () => MoveAttachment(attachment, -1)));
            actions.Children.Add(MakeMiniButton("\uE70D", "下移", () => MoveAttachment(attachment, 1)));
            actions.Children.Add(MakeMiniButton("\uE74D", "删除", () => RemoveAttachment(attachment)));
            Grid.SetColumn(actions, 1);
            footer.Children.Add(actions);
            stack.Children.Add(footer);

            card.Child = stack;
            items.Add(card);
        }

        AttachmentItems.ItemsSource = items;
        Localization.Apply(AttachmentItems);
        Localization.Apply(AttachmentCountText);
    }

    private Button MakeMiniButton(string glyph, string tooltip, Action action)
    {
        var button = new Button
        {
            Width = 26,
            Height = 26,
            Padding = new Thickness(0),
            CornerRadius = new CornerRadius(7),
            Background = new SolidColorBrush(Colors.Transparent),
            BorderThickness = new Thickness(0),
        };
        button.Content = new FontIcon { Glyph = glyph, FontSize = 9 };
        ToolTipService.SetToolTip(button, tooltip);
        button.Click += (_, _) => action();
        return button;
    }

    private void MoveAttachment(AttachmentItem attachment, int delta)
    {
        var list = _state.Board.Attachments;
        var index = list.IndexOf(attachment);
        var target = index + delta;
        if (index < 0 || target < 0 || target >= list.Count)
        {
            return;
        }

        list.RemoveAt(index);
        list.Insert(target, attachment);
        BuildAttachments();
        ScheduleSave();
        SchedulePreview();
    }

    private void RemoveAttachment(AttachmentItem attachment)
    {
        _state.RemoveAttachment(attachment);
        BuildAttachments();
        SchedulePreview();
    }

    private void UpdateHeaderSummaryAndAttachments()
    {
        UpdateHeaderSummary();
        BuildAttachments();
    }

    private void RebuildAttachments()
    {
        BuildAttachments();
    }

    private void FontCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppress || FontCombo.SelectedItem is not FontOption option)
        {
            return;
        }

        _state.UseFont(option);
        OnBoardChanged(lightRefresh: false);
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
            _suppress = true;
            try
            {
                RefreshFonts();
            }
            finally
            {
                _suppress = false;
            }

            RebuildSectionChips();
            SchedulePreview();
        }
        catch (Exception ex)
        {
            await ShowDialogAsync("无法导入字体", ex.Message);
        }
    }

    private void ModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppress || ModeCombo.SelectedIndex < 0)
        {
            return;
        }

        _state.Board.Background.Mode = ModeFromIndex(ModeCombo.SelectedIndex);
        _state.Board.Background.PresetId = "";
        RebuildPresets();
        OnBoardChanged(lightRefresh: true);
    }

    private void TwoPagesToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_suppress) return;
        _state.Board.AllowTwoPages = TwoPagesToggle.IsOn;
        OnBoardChanged(lightRefresh: false);
    }

    private void ExportAttachmentsToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_suppress) return;
        _state.Board.ExportAttachments = ExportAttachmentsToggle.IsOn;
        ScheduleSave();
    }

    private void ApplyAllColors_Click(object sender, RoutedEventArgs e)
    {
        foreach (var section in _state.Board.Sections)
        {
            section.TitleColorOverride = null;
            section.DetailColorOverride = null;
            foreach (var item in section.Items)
            {
                item.ColorOverride = null;
            }
        }

        RebuildSectionUi();
        OnBoardChanged(lightRefresh: true);
    }

    private void MoveUpButton_Click(object sender, RoutedEventArgs e)
    {
        MoveSection(-1);
    }

    private void MoveDownButton_Click(object sender, RoutedEventArgs e)
    {
        MoveSection(1);
    }

    private void MoveSection(int delta)
    {
        if (_section == null) return;
        var sections = _state.Board.Sections;
        var index = sections.IndexOf(_section);
        var target = index + delta;
        if (index < 0 || target < 0 || target >= sections.Count) return;
        sections.RemoveAt(index);
        sections.Insert(target, _section);
        RebuildSectionChips();
        RebuildSectionUi();
        OnBoardChanged(lightRefresh: true);
    }

    private void AddItemButton_Click(object sender, RoutedEventArgs e)
    {
        if (_section == null) return;
        _section.Items.Add(new HomeworkItem());
        RebuildSectionUi();
        OnBoardChanged(lightRefresh: false);

        var last = ItemsPanel.Children.OfType<Border>().LastOrDefault();
        if (last?.Child is Grid grid)
        {
            var box = grid.Children.OfType<TextBox>().FirstOrDefault();
            box?.Focus(FocusState.Programmatic);
        }
    }

    private void ManageSubjects_Click(object sender, RoutedEventArgs e)
    {
        _state.Save();
        Main.GoToSettings();
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        _state.Save();
        Main.GoToSettings();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        _state.Save();
        Main.GoToStart();
    }

    private void PrevPageButton_Click(object sender, RoutedEventArgs e)
    {
        if (_previewPage > 0)
        {
            _previewPage--;
            SchedulePreview();
        }
    }

    private void NextPageButton_Click(object sender, RoutedEventArgs e)
    {
        if (_plan != null && _previewPage < _plan.Pages.Count - 1)
        {
            _previewPage++;
            SchedulePreview();
        }
    }

    private async void AddAttachmentButton_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker
        {
            SuggestedStartLocation = PickerLocationId.PicturesLibrary,
            ViewMode = PickerViewMode.Thumbnail,
        };
        foreach (var ext in new[] { ".png", ".jpg", ".jpeg", ".webp", ".bmp", ".gif" })
        {
            picker.FileTypeFilter.Add(ext);
        }

        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(Main));
        var files = await picker.PickMultipleFilesAsync();
        if (files == null || files.Count == 0)
        {
            return;
        }

        var errors = new List<string>();
        foreach (var file in files)
        {
            try
            {
                _state.AddAttachment(file.Path);
            }
            catch (Exception ex)
            {
                errors.Add($"{file.Name}：{ex.Message}");
            }
        }

        BuildAttachments();
        UpdateHeaderSummary();
        SchedulePreview();

        if (errors.Count > 0)
        {
            await ShowDialogAsync("部分附件未添加", string.Join("\n", errors));
        }
    }

    private async void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        if (_busy)
        {
            return;
        }

        _state.Save();
        var sections = _state.Board.ContentSections;
        var itemCount = sections.Sum(s => s.Items.Count(i => !string.IsNullOrWhiteSpace(i.Text)));
        if (itemCount == 0)
        {
            await ShowDialogAsync("还没有作业内容", "请先添加至少一条作业，再导出图片。");
            return;
        }

        var directory = GetExportDirectory();
        var baseName = BuildSuggestedFileName();

        var board = _state.Board.DeepClone();
        _busy = true;
        BusyOverlay.Visibility = Visibility.Visible;
        BusyText.Text = Localization.T("正在生成 4K 图片…");

        try
        {
            var export = await Task.Run(() =>
            {
                var plan = BoardRenderer.BuildPlan(board);
                var pageBytes = new List<byte[]>();
                for (var i = 0; i < plan.Pages.Count; i++)
                {
                    pageBytes.Add(BoardRenderer.RenderPagePng(board, plan, i, 3840));
                }

                byte[]? attachmentBytes = null;
                if (board.ExportAttachments && board.Attachments.Count > 0)
                {
                    attachmentBytes = AttachmentRenderer.RenderPng(board, 3840);
                }

                return (Pages: pageBytes, Attachments: attachmentBytes);
            });

            var saved = new List<string>();
            string? attachmentSavedPath = null;

            if (export.Pages.Count == 1)
            {
                var path = UniquePath(Path.Combine(directory, $"{baseName}.png"));
                File.WriteAllBytes(path, export.Pages[0]);
                saved.Add(path);
            }
            else
            {
                for (var i = 0; i < export.Pages.Count; i++)
                {
                    var pageSuffix = Localization.IsEnglish ? $"_page{i + 1}.png" : $"_第{i + 1}页.png";
                    var path = UniquePath(Path.Combine(directory, baseName + pageSuffix));
                    File.WriteAllBytes(path, export.Pages[i]);
                    saved.Add(path);
                }
            }

            if (export.Attachments != null)
            {
                var attachmentSuffix = Localization.IsEnglish ? "_attachments.png" : "_附件.png";
                var path = UniquePath(Path.Combine(directory, baseName + attachmentSuffix));
                File.WriteAllBytes(path, export.Attachments);
                saved.Add(path);
                attachmentSavedPath = path;
            }

            _state.Settings.LastExportFolder = directory;
            _state.RecordExport(board, saved, attachmentSavedPath);
            _state.Save();

            var result = await ShowExportDialogAsync(saved);
            if (result == ContentDialogResult.Primary)
            {
                OpenInExplorer(saved[0]);
            }
        }
        catch (Exception ex)
        {
            await ShowDialogAsync("导出失败", ex.Message);
        }
        finally
        {
            _busy = false;
            BusyOverlay.Visibility = Visibility.Collapsed;
        }
    }

    private string GetExportDirectory()
    {
        if (!string.IsNullOrWhiteSpace(_state.Settings.LastExportFolder) &&
            TryUseDirectory(_state.Settings.LastExportFolder))
        {
            return _state.Settings.LastExportFolder;
        }

        var candidates = new List<string>();
        var pictures = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
        if (!string.IsNullOrWhiteSpace(pictures))
        {
            candidates.Add(Path.Combine(pictures, "作业画板"));
        }

        var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        if (!string.IsNullOrWhiteSpace(desktop))
        {
            candidates.Add(Path.Combine(desktop, "作业画板"));
        }

        candidates.Add(Path.Combine(_state.DataDirectory, "Exports"));

        foreach (var candidate in candidates)
        {
            if (TryUseDirectory(candidate))
            {
                return candidate;
            }
        }

        return _state.DataDirectory;
    }

    private static bool TryUseDirectory(string path)
    {
        try
        {
            Directory.CreateDirectory(path);
            var probe = Path.Combine(path, ".write-test");
            File.WriteAllText(probe, "ok");
            File.Delete(probe);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private string BuildSuggestedFileName()
    {
        var board = _state.Board;
        var prefix = Localization.IsEnglish ? "WeeklyHomework" : "本周家庭作业";
        return $"{prefix}_{board.PeriodStart:yyyyMMdd}-{board.PeriodEnd:MMdd}_{DateTime.Now:HHmmss}";
    }

    private static string UniquePath(string path)
    {
        if (!File.Exists(path))
        {
            return path;
        }

        var directory = Path.GetDirectoryName(path) ?? "";
        var name = Path.GetFileNameWithoutExtension(path);
        var extension = Path.GetExtension(path);
        for (var i = 2; i < 100; i++)
        {
            var candidate = Path.Combine(directory, $"{name} ({i}){extension}");
            if (!File.Exists(candidate))
            {
                return candidate;
            }
        }

        return path;
    }

    private static void OpenInExplorer(string path)
    {
        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{path}\"")
            {
                UseShellExecute = true,
            });
        }
        catch
        {
            // Nothing else to do.
        }
    }

    private async Task<ContentDialogResult> ShowExportDialogAsync(List<string> paths)
    {
        var panel = new StackPanel { Spacing = 8 };
        panel.Children.Add(new TextBlock
        {
            Text = paths.Count > 1 ? $"已导出 {paths.Count} 张 4K 图片：" : "已导出 4K 图片：",
            FontSize = 13,
        });
        foreach (var path in paths)
        {
            panel.Children.Add(new TextBlock
            {
                Text = path,
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap,
                Foreground = (Brush)Application.Current.Resources["AppTextMutedBrush"],
            });
        }

        Localization.Apply(panel);
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = Localization.T("导出完成"),
            Content = new ScrollViewer { Content = panel, MaxHeight = 280 },
            PrimaryButtonText = Localization.T("打开文件夹"),
            CloseButtonText = Localization.T("完成"),
            DefaultButton = ContentDialogButton.Primary,
        };
        return await dialog.ShowAsync();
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
