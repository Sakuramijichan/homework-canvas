using System;
using HomeworkCanvas.Services;
using Microsoft.UI.Xaml;

namespace HomeworkCanvas;

public partial class App : Application
{
    private Window? _window;

    public AppState State { get; } = new();

    public static App Instance => (App)Current;

    public MainWindow? MainWindow => _window as MainWindow;

    public App()
    {
        UnhandledException += (_, e) => CrashLog.Write(e.Exception, "App.UnhandledException");
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            CrashLog.Write(e.ExceptionObject as Exception ?? new Exception("Unknown"), "AppDomain.UnhandledException");

        try
        {
            InitializeComponent();
            State.Load();
        }
        catch (Exception ex)
        {
            CrashLog.Write(ex, "App construction");
            throw;
        }
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        try
        {
            _window = new MainWindow();
            _window.Activate();
        }
        catch (Exception ex)
        {
            CrashLog.Write(ex, "OnLaunched");
            throw;
        }
    }
}
