using System.Text.Json;

namespace WinWatch.Core;

/// <summary>
/// Loads and saves <see cref="WidgetSettings"/> as JSON. The path is injectable so the
/// store can be unit tested without touching the real user profile.
/// </summary>
public sealed class SettingsStore(string filePath)
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
    };

    public string FilePath { get; } = filePath ?? throw new ArgumentNullException(nameof(filePath));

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
            var settings = JsonSerializer.Deserialize<WidgetSettings>(json, SerializerOptions)
                           ?? new WidgetSettings();

            MigrateLegacyWindowSize(json, settings);
            return settings;
        }
        catch
        {
            return new WidgetSettings();
        }
    }

    /// <summary>
    /// Writes the file through a temporary neighbour and swaps it in, so a crash cannot
    /// leave a half-written settings file behind.
    /// </summary>
    public void Save(WidgetSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var temporaryPath = FilePath + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(settings, SerializerOptions));
        File.Move(temporaryPath, FilePath, overwrite: true);
    }

    /// <summary>
    /// Older builds stored a separate window width and height. When the file has no
    /// <c>WindowSize</c> yet, keep the stored width so the widget keeps its size.
    /// </summary>
    private static void MigrateLegacyWindowSize(string json, WidgetSettings settings)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Object ||
            root.TryGetProperty(nameof(WidgetSettings.WindowSize), out _))
        {
            return;
        }

        if (root.TryGetProperty("WindowWidth", out var legacy) && legacy.TryGetDouble(out var width))
        {
            settings.WindowSize = width;
        }
    }
}
