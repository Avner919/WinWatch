using System.Windows;
using System.Windows.Media;

namespace WinWatch;

/// <summary>
/// Typography shared by both dials. The digit face is a font embedded in the assembly
/// (<c>Fonts/Comforter-Regular.ttf</c>), so the widget looks the same on machines where the
/// font is not installed.
/// </summary>
internal static class Typography
{
    private static readonly Uri FontFolder =
        new("pack://application:,,,/WinWatch;component/Fonts/", UriKind.Absolute);

    /// <summary>Comforter, loaded from the embedded resource.</summary>
    public static FontFamily Digits { get; } = new(FontFolder, "./#Comforter");

    public static Typeface DigitTypeface { get; } =
        new(Digits, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
}
