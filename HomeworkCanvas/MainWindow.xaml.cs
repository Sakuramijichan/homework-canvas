using System;
using System.IO;
using HomeworkCanvas.Pages;
using HomeworkCanvas.Services;
using Microsoft.UI;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Graphics;
using Windows.UI;
using WinRT.Interop;

namespace HomeworkCanvas;

public sealed partial class MainWindow : Window
{
    public AppState State => App.Instance.State;
    public XamlRoot? Root => RootGrid.XamlRoot;

    public MainWindow()
    {
        InitializeComponent();
        Localization.Language = State.Settings.Language;
        Title = Localization.T("作业画板");
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(TitleBarDragArea);

        var appWindow = GetAppWindow();
        appWindow.Title = Title;
        appWindow.Resize(new SizeInt32(1460, 920));
        CenterWindow(appWindow);
        ConfigureTitleBar(appWindow);
        SetWindowIcon(appWindow);
        ApplyUiTheme();
        Localization.Apply(RootGrid);

        RootFrame.Navigated += (_, _) =>
        {
            UpdateNavigationState();
            Localization.Apply(RootGrid);
        };
        RootGrid.Loaded += (_, _) => Localization.Apply(RootGrid);
        RootFrame.Navigate(typeof(StartPage));
        Closed += (_, _) => State.Save();
    }

    public void ReloadForLanguage()
    {
        Localization.Language = State.Settings.Language;
        Title = Localization.T("作业画板");
        GetAppWindow().Title = Title;
        Localization.Apply(RootGrid);
        var page = RootFrame.CurrentSourcePageType;
        if (page != null)
        {
            RootFrame.Navigate(page);
        }

        UpdateNavigationState();
    }

    public void GoToStart() => RootFrame.Navigate(typeof(StartPage));

    public void GoToEditor()
    {
        if (State.Board.Sections.Count == 0)
        {
            GoToStart();
            return;
        }

        RootFrame.Navigate(typeof(EditorPage));
    }

    public void GoToSettings() => RootFrame.Navigate(typeof(SettingsPage));

    public void GoToHistory() => RootFrame.Navigate(typeof(HistoryPage));

    public AppWindow GetAppWindow()
    {
        var hwnd = WindowNative.GetWindowHandle(this);
        var id = Win32Interop.GetWindowIdFromWindow(hwnd);
        return AppWindow.GetFromWindowId(id);
    }

    public void ApplyUiTheme()
    {
        var performance = string.Equals(State.Settings.UiTheme, "performance", StringComparison.OrdinalIgnoreCase);

        if (performance)
        {
            try
            {
                SystemBackdrop = null;
            }
            catch
            {
                // Ignore.
            }

            RootGrid.Background = new SolidColorBrush(Color.FromArgb(255, 9, 13, 20));
            return;
        }

        RootGrid.Background = new SolidColorBrush(Colors.Transparent);
        try
        {
            SystemBackdrop = new MicaBackdrop { Kind = MicaKind.BaseAlt };
        }
        catch
        {
            try
            {
                SystemBackdrop = new DesktopAcrylicBackdrop();
            }
            catch
            {
                RootGrid.Background = new SolidColorBrush(Color.FromArgb(255, 9, 13, 20));
            }
        }
    }

    private static void CenterWindow(AppWindow window)
    {
        var display = DisplayArea.GetFromWindowId(window.Id, DisplayAreaFallback.Primary);
        var area = display.WorkArea;
        var size = window.Size;
        var x = area.X + Math.Max(0, (area.Width - size.Width) / 2);
        var y = area.Y + Math.Max(0, (area.Height - size.Height) / 2);
        window.Move(new PointInt32(x, y));
    }

    private void ConfigureTitleBar(AppWindow appWindow)
    {
        var titleBar = appWindow.TitleBar;
        titleBar.ButtonBackgroundColor = Colors.Transparent;
        titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
        titleBar.ButtonForegroundColor = Colors.White;
        titleBar.ButtonInactiveForegroundColor = Color.FromArgb(150, 255, 255, 255);
        titleBar.ButtonHoverBackgroundColor = Color.FromArgb(24, 255, 255, 255);
        titleBar.ButtonHoverForegroundColor = Colors.White;
        titleBar.ButtonPressedBackgroundColor = Color.FromArgb(36, 255, 255, 255);
        titleBar.ButtonPressedForegroundColor = Colors.White;
    }

    private static void SetWindowIcon(AppWindow appWindow)
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Assets", "AppIcon.ico");
            if (File.Exists(path))
            {
                appWindow.SetIcon(path);
            }
        }
        catch
        {
            // The window still works without a custom taskbar icon.
        }
    }

    private void UpdateNavigationState()
    {
        var page = RootFrame.CurrentSourcePageType;
        SetNavVisual(HomeNavButton, HomeNavIcon, HomeNavLabel, page == typeof(StartPage));
        SetNavVisual(EditorNavButton, EditorNavIcon, EditorNavLabel, page == typeof(EditorPage));
        SetNavVisual(HistoryNavButton, HistoryNavIcon, HistoryNavLabel, page == typeof(HistoryPage));
        SetNavVisual(SettingsNavButton, SettingsNavIcon, SettingsNavLabel, page == typeof(SettingsPage));

        EditorNavButton.IsEnabled = State.Board.Sections.Count > 0;
        NewWeekNavButton.IsEnabled = State.Board.Sections.Count > 0;
    }

    private static void SetNavVisual(Button button, FontIcon icon, TextBlock label, bool selected)
    {
        var accent = (SolidColorBrush)Application.Current.Resources["AppAccentBrush"];
        var secondary = (SolidColorBrush)Application.Current.Resources["AppTextSecondaryBrush"];
        button.Background = selected
            ? new SolidColorBrush(Color.FromArgb(30, 34, 211, 238))
            : new SolidColorBrush(Colors.Transparent);
        icon.Foreground = selected ? accent : secondary;
        label.Foreground = selected ? accent : secondary;
        label.FontWeight = selected ? Microsoft.UI.Text.FontWeights.SemiBold : Microsoft.UI.Text.FontWeights.Normal;
    }

    private void HomeNavButton_Click(object sender, RoutedEventArgs e) => GoToStart();

    private void EditorNavButton_Click(object sender, RoutedEventArgs e) => GoToEditor();

    private void HistoryNavButton_Click(object sender, RoutedEventArgs e) => GoToHistory();

    private void SettingsNavButton_Click(object sender, RoutedEventArgs e) => GoToSettings();

    private async void NewWeekNavButton_Click(object sender, RoutedEventArgs e)
    {
        if (State.Board.Sections.Count == 0)
        {
            GoToStart();
            return;
        }

        var hasContent = State.Board.ContentSections.Count > 0 || State.Board.Attachments.Count > 0;
        var dialog = new ContentDialog
        {
            XamlRoot = Root,
            Title = Localization.T("开始新的一周？"),
            Content = new TextBlock
            {
                Text = Localization.T(hasContent
                    ? "本周内容会先保存到「历史作业」，然后按固定项目重新生成一份本周作业。"
                    : "会按固定项目重新生成一份本周作业。"),
                TextWrapping = TextWrapping.Wrap,
            },
            PrimaryButtonText = Localization.T("开始新周"),
            CloseButtonText = Localization.T("取消"),
            DefaultButton = ContentDialogButton.Close,
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            State.StartNewWeekManually();
            GoToStart();
        }
    }
}
