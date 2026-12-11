using WinWatch.Core;
using Xunit;

namespace WinWatch.Tests;

public sealed class SettingsStoreTests : IDisposable
{
    private readonly string _directory =
        Path.Combine(Path.GetTempPath(), "WinWatch.Tests", Guid.NewGuid().ToString("N"));

    private string SettingsPath => Path.Combine(_directory, "settings.json");

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, recursive: true);
            }
        }
        catch
        {
            // A leftover temp directory must never fail a test run.
        }
    }

    [Fact]
    public void Load_returns_defaults_when_the_file_is_missing()
    {
        var settings = new SettingsStore(SettingsPath).Load();
        var defaults = new WidgetSettings();

        Assert.Equal(defaults.IsAnalog, settings.IsAnalog);
        Assert.Equal(defaults.Use24Hour, settings.Use24Hour);
        Assert.Equal(defaults.Opacity, settings.Opacity);
        Assert.Equal(defaults.WindowWidth, settings.WindowWidth);
        Assert.Equal(defaults.WindowHeight, settings.WindowHeight);
        Assert.Equal(defaults.AlwaysOnTop, settings.AlwaysOnTop);
        Assert.Equal(defaults.Theme, settings.Theme);
        Assert.Null(settings.WindowLeft);
        Assert.Null(settings.WindowTop);
    }

    [Fact]
    public void Round_trip_keeps_every_value()
    {
        var store = new SettingsStore(SettingsPath);
        store.Save(new WidgetSettings
        {
            IsAnalog = false,
            Use24Hour = false,
            Opacity = 0.65,
            WindowWidth = 420,
            WindowHeight = 380,
            AlwaysOnTop = false,
            Theme = "Neon",
            WindowLeft = 1234.5,
            WindowTop = -42,
        });

        var loaded = store.Load();

        Assert.False(loaded.IsAnalog);
        Assert.False(loaded.Use24Hour);
        Assert.Equal(0.65, loaded.Opacity);
        Assert.Equal(420, loaded.WindowWidth);
        Assert.Equal(380, loaded.WindowHeight);
        Assert.False(loaded.AlwaysOnTop);
        Assert.Equal("Neon", loaded.Theme);
        Assert.Equal(1234.5, loaded.WindowLeft);
        Assert.Equal(-42, loaded.WindowTop);
    }

    [Theory]
    [InlineData("{ not json")]
    [InlineData("null")]
    [InlineData("[]")]
    public void Unreadable_json_falls_back_to_defaults(string json)
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(SettingsPath, json);

        var settings = new SettingsStore(SettingsPath).Load();

        Assert.Equal(new WidgetSettings().WindowWidth, settings.WindowWidth);
        Assert.Equal(new WidgetSettings().Theme, settings.Theme);
    }

    [Fact]
    public void Save_creates_missing_directories()
    {
        var nestedPath = Path.Combine(_directory, "nested", "deeper", "settings.json");

        new SettingsStore(nestedPath).Save(new WidgetSettings());

        Assert.True(File.Exists(nestedPath));
    }

    [Fact]
    public void Default_path_lives_in_the_winwatch_appdata_folder()
    {
        Assert.EndsWith(Path.Combine("WinWatch", "settings.json"), SettingsStore.DefaultPath);
    }

    [Fact]
    public void Constructor_rejects_a_null_path()
    {
        Assert.Throws<ArgumentNullException>(() => new SettingsStore(null!));
    }
}
