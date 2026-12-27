using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Windows.UI;

namespace HomeworkCanvas.Pages;

public sealed partial class StartPage : Page
{
    private readonly AppState _state;
    private readonly HashSet<string> _selectedIds = new(StringComparer.OrdinalIgnoreCase);

    public StartPage()
    {
        InitializeComponent();
        _state = App.Instance.State;
        Loaded += (_, _) => Localization.Apply(this);
    }

    private MainWindow Main => App.Instance.MainWindow!;

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        Reload();
    }

    private void Reload()
    {
        var board = _state.Board;
        var locked = _state.Settings.IsBoardLocked && board.Sections.Count > 0;

        LockedSummary.Visibility = locked ? Visibility.Visible : Visibility.Collapsed;
        PickerPanel.Visibility = locked ? Visibility.Collapsed : Visibility.Visible;
        ActionBar.Visibility = locked ? Visibility.Collapsed : Visibility.Visible;

        if (locked)
        {
            ShowLockedState();
            if (!string.IsNullOrWhiteSpace(_state.WeeklyRolloverNotice))
            {
                RolloverInfo.Message = _state.WeeklyRolloverNotice;
                RolloverInfo.IsOpen = true;
                _state.WeeklyRolloverNotice = null;
            }
            else
            {
                RolloverInfo.IsOpen = false;
            }

            Localization.Apply(this);
            return;
        }

        RolloverInfo.IsOpen = false;
        HeroTitle.Text = "把本周的作业，排成一张图。";
        _selectedIds.RemoveWhere(id => _state.Settings.FindSubject(id) == null);
        RebuildCards();
        Localization.Apply(this);
    }

    private void ShowLockedState()
    {
        var board = _state.Board;
        var itemCount = board.ContentSections.Sum(s => s.Items.Count(i => !string.IsNullOrWhiteSpace(i.Text)));
        LockedCountText.Text = $"{board.Sections.Count} 个学科";
        LockedSubtitle.Text = itemCount > 0
            ? $"{board.Sections.Count} 个学科 · {itemCount} 项作业已填写。需要增删学科时，请前往设置中的「本周学科」。"
            : "学科已固定。需要增删学科时，请前往设置中的「本周学科」。";
        HeroTitle.Text = itemCount > 0 ? "本周的作业，已经排好了。" : "开始安排这一周。";

        LockedSectionsPanel.Children.Clear();
        for (var i = 0; i < board.Sections.Count; i++)
        {
            var section = board.Sections[i];
            var subject = _state.Settings.FindSubject(section.SubjectId);
            var accent = UiColors.Parse(subject?.Accent ?? "#22D3EE", Color.FromArgb(255, 34, 211, 238));
            var count = section.Items.Count(x => !string.IsNullOrWhiteSpace(x.Text));

            var card = new Border
            {
                Width = 206,
                Height = 88,
                CornerRadius = new CornerRadius(16),
                Background = new SolidColorBrush(Color.FromArgb(26, accent.R, accent.G, accent.B)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(80, accent.R, accent.G, accent.B)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(14, 12, 14, 12),
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var number = new Border
            {
                Width = 34,
                Height = 34,
                CornerRadius = new CornerRadius(10),
                Background = new SolidColorBrush(accent),
                VerticalAlignment = VerticalAlignment.Top,
            };
            number.Child = new TextBlock
            {
                Text = ColorUtil.NumberToChinese(i + 1),
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromArgb(255, 8, 21, 26)),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            Grid.SetColumn(number, 0);
            grid.Children.Add(number);

            var text = new StackPanel
            {
                Margin = new Thickness(10, 1, 0, 0),
                Spacing = 4,
            };
            text.Children.Add(new TextBlock
            {
                Text = section.SubjectName,
                FontSize = 16,
                FontWeight = FontWeights.SemiBold,
                TextTrimming = TextTrimming.CharacterEllipsis,
            });
            text.Children.Add(new TextBlock
            {
                Text = count == 0 ? "待添加内容" : $"{count} 项作业",
                FontSize = 11.5,
                Foreground = (Brush)Application.Current.Resources["AppTextMutedBrush"],
            });
            Grid.SetColumn(text, 1);
            grid.Children.Add(text);

            card.Child = grid;
            LockedSectionsPanel.Children.Add(card);
        }
    }

    private void RebuildCards()
    {
        var subjects = _state.Settings.Subjects
            .Where(s => s.ShowOnHome)
            .OrderBy(s => s.SortOrder)
            .ToList();
        ApplyGroup(MainGroup, MainSubjectItems, MainCount, subjects, "main");
        ApplyGroup(HumanitiesGroup, HumanitiesSubjectItems, HumanitiesCount, subjects, "humanities");
        ApplyGroup(ScienceGroup, ScienceSubjectItems, ScienceCount, subjects, "science");
        ApplyGroup(OtherGroup, OtherSubjectItems, OtherCount, subjects, "other");
        NoSubjectsHint.Visibility = subjects.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

        SelectionCountText.Text = $"已选 {_selectedIds.Count} 个";
        StartButton.IsEnabled = _selectedIds.Count > 0;
        StartButton.Content = _selectedIds.Count > 0
            ? $"开始制作（{_selectedIds.Count} 个学科）"
            : "开始制作";
        ActionHint.Text = _selectedIds.Count > 0
            ? $"已选择 {_selectedIds.Count} 个学科，确认后将固定本周范围"
            : "选好学科后即可开始编辑";
        Localization.Apply(this);
    }

    private void ApplyGroup(
        StackPanel group,
        ItemsControl itemsControl,
        TextBlock countLabel,
        List<SubjectDefinition> subjects,
        string category)
    {
        var groupSubjects = subjects.Where(s =>
                string.Equals(
                    string.IsNullOrWhiteSpace(s.Category) ? "other" : s.Category,
                    category,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();

        group.Visibility = groupSubjects.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        countLabel.Text = $"{groupSubjects.Count} 个";
        itemsControl.ItemsSource = groupSubjects.Select(BuildCard).ToList();
    }

    private SubjectCardVm BuildCard(SubjectDefinition subject)
    {
        var selected = _selectedIds.Contains(subject.Id);
        var accent = UiColors.Parse(subject.Accent, Color.FromArgb(255, 34, 211, 238));
        var displayName = Localization.Subject(subject.Name);
        return new SubjectCardVm
        {
            Id = subject.Id,
            Name = subject.Name,
            Initial = string.IsNullOrWhiteSpace(displayName) ? "?" : displayName[..1],
            AccentBrush = new SolidColorBrush(accent),
            CardBackground = new SolidColorBrush(selected
                ? Color.FromArgb(36, accent.R, accent.G, accent.B)
                : Color.FromArgb(16, 255, 255, 255)),
            CardBorderBrush = new SolidColorBrush(selected
                ? Color.FromArgb(155, accent.R, accent.G, accent.B)
                : Color.FromArgb(32, 255, 255, 255)),
            BorderThickness = new Thickness(selected ? 2 : 1),
            CheckVisibility = selected ? Visibility.Visible : Visibility.Collapsed,
        };
    }

    private void SubjectCard_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string id })
        {
            return;
        }

        if (!_selectedIds.Add(id))
        {
            _selectedIds.Remove(id);
        }

        RebuildCards();
    }

    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        StartBoard();
    }

    private void ContinueButton_Click(object sender, RoutedEventArgs e)
    {
        Main.GoToEditor();
    }

    private void StartBoard()
    {
        if (_selectedIds.Count == 0)
        {
            return;
        }

        foreach (var subject in _state.Settings.Subjects.OrderBy(s => s.SortOrder))
        {
            if (_selectedIds.Contains(subject.Id))
            {
                _state.AddSection(subject);
            }
        }

        _state.Settings.IsBoardLocked = true;
        _state.Save();
        Main.GoToEditor();
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        Main.GoToSettings();
    }
}

public sealed class SubjectCardVm
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Initial { get; init; } = "";
    public Brush AccentBrush { get; init; } = new SolidColorBrush(Colors.Transparent);
    public Brush CardBackground { get; init; } = new SolidColorBrush(Colors.Transparent);
    public Brush CardBorderBrush { get; init; } = new SolidColorBrush(Colors.Transparent);
    public Thickness BorderThickness { get; init; } = new Thickness(1);
    public Visibility CheckVisibility { get; init; }
}
