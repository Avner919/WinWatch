using System.Text.Json;

namespace WinWatch.Core;

/// <summary>
/// Loads and saves <see cref="WidgetSettings"/> as JSON. The path is injectable so the
/// store can be unit tested without touching the real user profile.
/// </summary>
public sealed class SettingsStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
    };

    public SettingsStore(string filePath)
    {
        FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
    }

    public string FilePath { get; }

    public static string DefaultPath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "WinWatch",
            "settings.json");

    /// <summary>
    /// Loads settings. A missing or unreadable file yields defaults, because the widget
    /// must never fail to start because of its settings file.
    /// </summary>
    public WidgetSettings Load()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                return new WidgetSettings();
            }

            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<WidgetSettings>(json, SerializerOptions)
                   ?? new WidgetSettings();
        }
        catch
        {
            return new WidgetSettings();
        }
    }

    public void Save(WidgetSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(FilePath, JsonSerializer.Serialize(settings, SerializerOptions));
    }
}
