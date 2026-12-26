using System.IO;
using System.Text.Json;
using Chipher.Logging;

namespace Chipher.Resources;

public sealed class AppSettings
{
    public bool RememberEmail { get; set; }
    public string? LastEmail { get; set; }
    public bool AutoStart { get; set; }
}

public static class SettingsService
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Chipher", "settings.json");

    private static AppSettings? _current;
    public static AppSettings Current => _current ??= Load();

    private static AppSettings Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return new AppSettings();
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath))
                   ?? new AppSettings();
        }
        catch (Exception ex)
        {
            Logs.For("app").Error("Ошибка загрузки настроек", ex);
            return new AppSettings();
        }
    }

    public static void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath,
                JsonSerializer.Serialize(Current, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            Logs.For("app").Error("Ошибка сохранения настроек", ex);
        }
    }
}
