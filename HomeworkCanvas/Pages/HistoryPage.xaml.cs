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
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.UI;

namespace HomeworkCanvas.Pages;

public sealed partial class HistoryPage : Page
{
    private readonly AppState _state;

    public HistoryPage()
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
        var entries = _state.GetHistory();
        HistoryItems.Children.Clear();
        EmptyPanel.Visibility = entries.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        ClearHistoryButton.IsEnabled = entries.Count > 0;
        HistoryCountText.Text = entries.Count == 0 ? "暂无记录" : $"共 {entries.Count} 条";

        foreach (var entry in entries)
        {
            HistoryItems.Children.Add(BuildEntryCard(entry));
        }

        Localization.Apply(this);
    }

    private UIElement BuildEntryCard(HomeworkHistoryEntry entry)
    {
        var accent = GetAccent(entry);
        var card = new Border
        {
            Background = (Brush)Application.Current.Resources["AppCardBrush"],
            BorderBrush = (Brush)Application.Current.Resources["AppCardBorderBrush"],
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(20),
            Padding = new Thickness(14),
        };

        var grid = new Grid { ColumnSpacing = 16 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(280) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        grid.Children.Add(BuildThumbnail(entry, accent));

        var details = new StackPanel
        {
            Spacing = 8,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 2, 0, 2),
        };
        var titleRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        titleRow.Children.Add(new TextBlock
        {
            Text = ColorUtil.FormatPeriod(entry.PeriodStart, entry.PeriodEnd),
            FontSize = 19,
            FontWeight = FontWeights.Bold,
            VerticalAlignment = VerticalAlignment.Center,
        });
        titleRow.Children.Add(new Border
        {
            Background = entry.Exported
                ? new SolidColorBrush(Color.FromArgb(30, 34, 211, 238))
                : new SolidColorBrush(Color.FromArgb(24, 148, 163, 184)),
            CornerRadius = new CornerRadius(7),
            Padding = new Thickness(8, 3, 8, 3),
            VerticalAlignment = VerticalAlignment.Center,
            Child = new TextBlock
            {
                Text = entry.Exported ? "已导出" : "自动归档",
                FontSize = 10,
                Foreground = entry.Exported
                    ? new SolidColorBrush(Color.FromArgb(255, 34, 211, 238))
                    : new SolidColorBrush(Color.FromArgb(255, 148, 163, 184)),
            },
        });
        details.Children.Add(titleRow);

        details.Children.Add(new TextBlock
        {
            Text = $"{entry.SubjectNames.Count} 个学科 · {entry.ItemCount} 项作业  ·  " +
                   $"{(entry.Exported ? "导出" : "归档")}于 {entry.GeneratedAt:yyyy.MM.dd HH:mm}",
            FontSize = 11.5,
            Foreground = (Brush)Application.Current.Resources["AppTextSecondaryBrush"],
        });

        if (entry.SubjectNames.Count > 0)
        {
            var chips = new WrapPanel { HorizontalSpacing = 6, VerticalSpacing = 6 };
            foreach (var name in entry.SubjectNames.Take(8))
            {
                chips.Children.Add(new Border
                {
                    Background = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255)),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(7),
                    Padding = new Thickness(8, 3, 8, 3),
                    Child = new TextBlock
                    {
                        Text = name,
                        FontSize = 10.5,
                        Foreground = (Brush)Application.Current.Resources["AppTextSecondaryBrush"],
                    },
                });
            }
            details.Children.Add(chips);
        }

        Grid.SetColumn(details, 1);
        grid.Children.Add(details);

        var actions = BuildActions(entry);
        Grid.SetColumn(actions, 2);
        grid.Children.Add(actions);

        card.Child = grid;
        return card;
    }

    private UIElement BuildThumbnail(HomeworkHistoryEntry entry, Color accent)
    {
        var border = new Border
        {
            Width = 280,
            Height = 158,
            CornerRadius = new CornerRadius(14),
            Background = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1),
                GradientStops =
                {
                    new GradientStop { Color = Color.FromArgb(255, 18, 28, 44), Offset = 0 },
                    new GradientStop { Color = Color.FromArgb(255, 28, 50, 68), Offset = 1 },
                },
            },
        };

        var imagePath = entry.ImagePaths?.FirstOrDefault(File.Exists);
        if (imagePath != null)
        {
            border.Child = new Image
            {
                Source = new BitmapImage
                {
                    DecodePixelWidth = 560,
                    UriSource = new Uri(imagePath),
                },
                Stretch = Stretch.UniformToFill,
            };
            return border;
        }

        var firstSubject = entry.SubjectNames?.FirstOrDefault();
        var displaySubject = Localization.Subject(firstSubject ?? "");
        var initial = string.IsNullOrWhiteSpace(displaySubject) ? "H" : displaySubject[..1];

        var panel = new Grid();
        panel.Children.Add(new Border
        {
            Width = 58,
            Height = 58,
            CornerRadius = new CornerRadius(18),
            Background = new SolidColorBrush(Color.FromArgb(30, accent.R, accent.G, accent.B)),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Child = new TextBlock
            {
                Text = initial,
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(accent),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            },
        });
        panel.Children.Add(new TextBlock
        {
            Text = entry.Exported ? "图片已归档" : "尚未导出图片",
            FontSize = 10.5,
            Foreground = new SolidColorBrush(Color.FromArgb(160, 255, 255, 255)),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 0, 10),
        });
        border.Child = panel;
        return border;
    }

    private StackPanel BuildActions(HomeworkHistoryEntry entry)
    {
        var actions = new StackPanel
        {
            Spacing = 6,
            Width = 136,
            VerticalAlignment = VerticalAlignment.Center,
        };

        var imagePath = entry.ImagePaths?.FirstOrDefault(File.Exists);
        if (imagePath != null)
        {
            actions.Children.Add(MakeButton("打开图片", true, () => OpenFile(imagePath)));
        }

        if ((entry.ImagePaths?.Count ?? 0) > 0 || entry.AttachmentImagePath != null)
        {
            actions.Children.Add(MakeButton("打开文件夹", false, () =>
            {
                var path = entry.ImagePaths?.FirstOrDefault(File.Exists) ?? entry.AttachmentImagePath;
                if (path != null)
                {
                    OpenFile(path, select: true);
                }
            }));
        }

        if (entry.Snapshot?.Sections.Count > 0)
        {
            actions.Children.Add(MakeButton("载入编辑", false, async () => await LoadEntryAsync(entry)));
        }

        actions.Children.Add(MakeButton("删除记录", false, async () => await DeleteEntryAsync(entry)));
        return actions;
    }

    private Button MakeButton(string text, bool primary, Action action)
    {
        var button = new Button
        {
            Content = text,
            Style = (Style)Application.Current.Resources[primary ? "PrimaryButtonStyle" : "SecondaryButtonStyle"],
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            MinHeight = 34,
            Height = 34,
            FontSize = 11.5,
            Padding = new Thickness(10, 3, 10, 3),
        };
        button.Click += (_, _) => action();
        return button;
    }

    private Button MakeButton(string text, bool primary, Func<Task> action)
    {
        var button = new Button
        {
            Content = text,
            Style = (Style)Application.Current.Resources[primary ? "PrimaryButtonStyle" : "SecondaryButtonStyle"],
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            MinHeight = 34,
            Height = 34,
            FontSize = 11.5,
            Padding = new Thickness(10, 3, 10, 3),
        };
        button.Click += async (_, _) => await action();
        return button;
    }

    private Color GetAccent(HomeworkHistoryEntry entry)
    {
        var section = entry.Snapshot.ContentSections.FirstOrDefault();
        var hex = section != null
            ? section.DetailColorOverride ?? entry.Snapshot.DetailColor
            : entry.Snapshot.DetailColor;
        return UiColors.Parse(hex, Color.FromArgb(255, 34, 211, 238));
    }

    private static void OpenFile(string path, bool select = false)
    {
        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe", select ? $"/select,\"{path}\"" : $"\"{path}\"")
            {
                UseShellExecute = true,
            });
        }
        catch
        {
            // Ignore shell failures.
        }
    }

    private async System.Threading.Tasks.Task LoadEntryAsync(HomeworkHistoryEntry entry)
    {
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = Localization.T("载入这一周的作业？"),
            Content = new TextBlock
            {
                Text = Localization.T("当前编辑页的内容会被这一周的历史记录替换。建议先导出或保留当前内容。"),
                TextWrapping = TextWrapping.Wrap,
            },
            PrimaryButtonText = Localization.T("载入"),
            CloseButtonText = Localization.T("取消"),
            DefaultButton = ContentDialogButton.Close,
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            _state.LoadBoardFromHistory(entry);
            Main.GoToEditor();
        }
    }

    private async System.Threading.Tasks.Task DeleteEntryAsync(HomeworkHistoryEntry entry)
    {
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = Localization.T("删除这条历史记录？"),
            Content = new TextBlock
            {
                Text = Localization.T("记录本身和归档的图片都会从本地删除，无法恢复。"),
                TextWrapping = TextWrapping.Wrap,
            },
            PrimaryButtonText = Localization.T("删除"),
            CloseButtonText = Localization.T("取消"),
            DefaultButton = ContentDialogButton.Close,
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            _state.DeleteHistoryEntry(entry);
            Reload();
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e) => Main.GoToStart();

    private void GoEditorButton_Click(object sender, RoutedEventArgs e) => Main.GoToEditor();

    private async void ClearHistoryButton_Click(object sender, RoutedEventArgs e)
    {
        if (_state.Settings.History.Count == 0)
        {
            return;
        }

        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = Localization.T("清空全部历史？"),
            Content = new TextBlock
            {
                Text = Localization.T("所有历史记录和归档图片都会从本地删除，无法恢复。"),
                TextWrapping = TextWrapping.Wrap,
            },
            PrimaryButtonText = Localization.T("清空"),
            CloseButtonText = Localization.T("取消"),
            DefaultButton = ContentDialogButton.Close,
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            _state.ClearHistory();
            Reload();
        }
    }
}
