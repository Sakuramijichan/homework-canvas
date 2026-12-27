using System;
using System.Diagnostics;
using System.IO;
using HomeworkCanvas.Services;

namespace HomeworkCanvas;

public static class CrashLog
{
    public static string Path => AppPaths.LogPath;

    public static void Write(string message)
    {
        Debug.WriteLine("[HomeworkCanvas] " + message);
        try
        {
            Directory.CreateDirectory(AppPaths.DataDirectory);
            File.AppendAllText(Path, $"[{DateTime.Now:O}] {message}\n\n");
        }
        catch
        {
            // Logging must never crash the app.
        }
    }

    public static void Write(Exception ex, string context)
    {
        Write($"{context}\n{ex}");
    }
}
