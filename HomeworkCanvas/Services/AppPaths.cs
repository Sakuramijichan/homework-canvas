using System;
using System.Collections.Generic;
using System.IO;

namespace HomeworkCanvas.Services;

public static class AppPaths
{
    public static string DataDirectory { get; } = ResolveDataDirectory();
    public static string AttachmentsDirectory => Path.Combine(DataDirectory, "Attachments");
    public static string FontsDirectory => Path.Combine(DataDirectory, "Fonts");
    public static string HistoryDirectory => Path.Combine(DataDirectory, "History");
    public static string LogPath => Path.Combine(DataDirectory, "crash.log");

    private static string ResolveDataDirectory()
    {
        var candidates = new List<string>();
        var explicitData = Environment.GetEnvironmentVariable("HOMEWORKCANVAS_DATA");
        if (!string.IsNullOrWhiteSpace(explicitData))
        {
            candidates.Add(explicitData);
        }

        var localAppData = Environment.GetEnvironmentVariable("LOCALAPPDATA");
        if (!string.IsNullOrWhiteSpace(localAppData))
        {
            candidates.Add(Path.Combine(localAppData, "HomeworkCanvas"));
        }

        var specialLocal = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (!string.IsNullOrWhiteSpace(specialLocal))
        {
            candidates.Add(Path.Combine(specialLocal, "HomeworkCanvas"));
        }

        candidates.Add(Path.Combine(AppContext.BaseDirectory, "HomeworkCanvasData"));
        candidates.Add(Path.Combine(Path.GetTempPath(), "HomeworkCanvas"));
        var documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        if (!string.IsNullOrWhiteSpace(documents))
        {
            candidates.Add(Path.Combine(documents, "HomeworkCanvas"));
        }

        foreach (var candidate in candidates)
        {
            try
            {
                Directory.CreateDirectory(candidate);
                Directory.CreateDirectory(Path.Combine(candidate, "Attachments"));
                Directory.CreateDirectory(Path.Combine(candidate, "Fonts"));
                Directory.CreateDirectory(Path.Combine(candidate, "History"));
                var probe = Path.Combine(candidate, ".write-test");
                File.WriteAllText(probe, DateTime.Now.ToString("O"));
                File.Delete(probe);
                return candidate;
            }
            catch
            {
                // Try the next writable location.
            }
        }

        return AppContext.BaseDirectory;
    }
}
