using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace HomeworkCanvas.Launcher;

internal static class Program
{
    private const string PayloadVersion = "1.2.0";
    private const string AppFolderName = "HomeCanvasApp";
    private const string DataFolderName = "HomeCanvasData";

    [STAThread]
    private static int Main()
    {
        try
        {
            var target = FindWritableDirectory(
                Path.Combine(LocalAppData(), "HomeworkCanvas", "app"),
                Path.Combine(Path.GetTempPath(), "HomeworkCanvas", "app"),
                Path.Combine(UserProfile(), "HomeworkCanvas", "app"),
                Path.Combine(AppContext.BaseDirectory, AppFolderName));

            var dataOverride = Environment.GetEnvironmentVariable("HOMEWORKCANVAS_DATA");
            var english = PrefersEnglish(string.IsNullOrWhiteSpace(dataOverride)
                ? Path.Combine(LocalAppData(), "HomeworkCanvas", "data")
                : dataOverride);

            var marker = Path.Combine(target, ".payload-version");
            var exe = Path.Combine(target, "HomeworkCanvas.exe");
            if (!File.Exists(exe) || !File.Exists(marker) || File.ReadAllText(marker) != PayloadVersion)
            {
                SplashWindow.Show(english);
                try
                {
                    ExtractPayload(target);
                }
                finally
                {
                    SplashWindow.Close();
                }
            }

            var data = string.IsNullOrWhiteSpace(dataOverride)
                ? FindWritableDirectory(
                    Path.Combine(LocalAppData(), "HomeworkCanvas", "data"),
                    Path.Combine(Path.GetTempPath(), "HomeworkCanvas", "data"),
                    Path.Combine(AppContext.BaseDirectory, DataFolderName),
                    Path.Combine(target, "data"))
                : Path.GetFullPath(dataOverride);
            Directory.CreateDirectory(data);

            Environment.SetEnvironmentVariable("HOMEWORKCANVAS_DATA", data);

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = exe,
                    WorkingDirectory = target,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                },
            };
            process.Start();
            return 0;
        }
        catch (Exception ex)
        {
            MessageBox(IntPtr.Zero, "作业画板启动失败：\n\n" + ex.Message, "作业画板", 0x10);
            return 1;
        }
    }

    private static bool PrefersEnglish(string dataDirectory)
    {
        try
        {
            var settingsPath = Path.Combine(dataDirectory, "settings.json");
            if (File.Exists(settingsPath))
            {
                using var document = JsonDocument.Parse(File.ReadAllText(settingsPath));
                if (document.RootElement.TryGetProperty("Language", out var language) &&
                    language.ValueKind == JsonValueKind.String)
                {
                    return language.GetString()?.StartsWith("en", StringComparison.OrdinalIgnoreCase) == true;
                }
            }
        }
        catch
        {
            // Fall back to the Windows display language.
        }

        return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("en", StringComparison.OrdinalIgnoreCase);
    }

    private static void ExtractPayload(string target)
    {
        var temp = target + ".extracting";
        if (Directory.Exists(temp))
        {
            Directory.Delete(temp, true);
        }

        Directory.CreateDirectory(temp);
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip")
                           ?? throw new InvalidDataException("内置程序包缺失。");
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        archive.ExtractToDirectory(temp, true);

        if (Directory.Exists(target))
        {
            Directory.Delete(target, true);
        }

        Directory.Move(temp, target);
        File.WriteAllText(Path.Combine(target, ".payload-version"), PayloadVersion);
    }

    private static string FindWritableDirectory(params string[] candidates)
    {
        foreach (var candidate in candidates)
        {
            try
            {
                var full = Path.GetFullPath(candidate);
                Directory.CreateDirectory(full);
                var probe = Path.Combine(full, ".write-test");
                File.WriteAllText(probe, "ok");
                File.Delete(probe);
                return full;
            }
            catch
            {
                // Try the next location.
            }
        }

        throw new IOException("找不到可写入的程序目录。");
    }

    private static string LocalAppData() =>
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    private static string UserProfile() =>
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);
}
