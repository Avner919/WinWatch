namespace WinWatch.Core;

/// <summary>
/// Persisted user settings. Kept deliberately small and serialisable.
/// </summary>
public sealed class WidgetSettings
{
    public bool IsAnalog { get; set; } = true;

    public bool Use24Hour { get; set; } = true;

    public double Opacity { get; set; } = 1.0;

    public double WindowWidth { get; set; } = 260;

    public double WindowHeight { get; set; } = 260;

    public bool AlwaysOnTop { get; set; } = true;

    public string Theme { get; set; } = "Light";

    /// <summary>Last window position, or <c>null</c> when it was never placed.</summary>
    public double? WindowLeft { get; set; }

    public double? WindowTop { get; set; }
}
