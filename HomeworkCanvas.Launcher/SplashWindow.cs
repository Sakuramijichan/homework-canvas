using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace HomeworkCanvas.Launcher;

internal static class SplashWindow
{
    private const int WsCaption = 0x00C00000;
    private const int WsSysMenu = 0x00080000;
    private const int WsVisible = 0x10000000;
    private const int WsChild = 0x40000000;
    private const int WmSetFont = 0x0030;
    private const int ColorWindow = 5;
    private const int DefaultGuiFont = 17;

    private static readonly WndProcDelegate WindowProc = DefWindowProc;
    private static IntPtr _handle;

    public static void Show(bool english = false)
    {
        try
        {
            var instance = GetModuleHandle(null);
            var windowClass = new WindowClassEx
            {
                Size = Marshal.SizeOf<WindowClassEx>(),
                WindowProc = Marshal.GetFunctionPointerForDelegate(WindowProc),
                Instance = instance,
                Background = (IntPtr)(ColorWindow + 1),
                ClassName = "HomeworkCanvasSplash",
            };
            RegisterClassEx(ref windowClass);

            const int width = 430;
            const int height = 168;
            var x = Math.Max(0, (GetSystemMetrics(0) - width) / 2);
            var y = Math.Max(0, (GetSystemMetrics(1) - height) / 2);
            _handle = CreateWindowEx(
                0,
                "HomeworkCanvasSplash",
                english ? "Homework Canvas" : "作业画板",
                WsCaption | WsSysMenu | WsVisible,
                x, y, width, height,
                IntPtr.Zero, IntPtr.Zero, instance, IntPtr.Zero);

            if (_handle == IntPtr.Zero)
            {
                return;
            }

            var text = CreateWindowEx(
                0,
                "STATIC",
                english
                    ? "Preparing Homework Canvas…\nThe first launch extracts required components; later launches are faster."
                    : "正在准备作业画板，请稍候…\n首次启动会解压必要组件，之后启动会更快。",
                WsChild | WsVisible,
                24, 30, width - 48, 76,
                _handle, IntPtr.Zero, instance, IntPtr.Zero);
            if (text != IntPtr.Zero)
            {
                SendMessage(text, WmSetFont, GetStockObject(DefaultGuiFont), (IntPtr)1);
            }

            ShowWindow(_handle, 5);
            UpdateWindow(_handle);
            SetForegroundWindow(_handle);
            Thread.Sleep(250);
        }
        catch
        {
            // A splash is optional; never block startup because of it.
        }
    }

    public static void Close()
    {
        try
        {
            if (_handle != IntPtr.Zero)
            {
                DestroyWindow(_handle);
                _handle = IntPtr.Zero;
            }
        }
        catch
        {
            // Ignore.
        }
    }

    private delegate IntPtr WndProcDelegate(IntPtr hWnd, uint message, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct WindowClassEx
    {
        public int Size;
        public uint Style;
        public IntPtr WindowProc;
        public int ClassExtra;
        public int WindowExtra;
        public IntPtr Instance;
        public IntPtr Icon;
        public IntPtr Cursor;
        public IntPtr Background;
        public string? MenuName;
        public string ClassName;
        public IntPtr SmallIcon;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern ushort RegisterClassEx(ref WindowClassEx windowClass);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateWindowEx(
        uint exStyle, string className, string windowName, int style,
        int x, int y, int width, int height,
        IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);

    [DllImport("user32.dll")]
    private static extern IntPtr DefWindowProc(IntPtr hWnd, uint message, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int command);

    [DllImport("user32.dll")]
    private static extern bool UpdateWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool DestroyWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int index);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandle(string? moduleName);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int message, IntPtr wParam, IntPtr lParam);

    [DllImport("gdi32.dll")]
    private static extern IntPtr GetStockObject(int index);
}
