namespace WinWatch.Core;

/// <summary>
/// Persisted user settings. Kept deliberately small and serialisable.
/// </summary>
public sealed class WidgetSettings
{
    public bool IsAnalog { get; set; } = true;

    public bool Use24Hour { get; set; } = true;

    public double Opacity { get; set; } = 1.0;

    /// <summary>Side of the square widget window, in pixels (50-800).</summary>
    public double WindowSize { get; set; } = 100;

    public bool AlwaysOnTop { get; set; } = true;

    /// <summary>Last window position, or <c>null</c> when it was never placed.</summary>
    public double? WindowLeft { get; set; }

    public double? WindowTop { get; set; }
}
