using System.Globalization;

namespace WinWatch.Core;

/// <summary>
/// Formats a time for the digital face, with a 24-hour or 12-hour clock.
/// </summary>
public static class TimeFormatter
{
    public static string Format(DateTime time, bool use24Hour)
    {
        if (use24Hour)
        {
            return time.ToString("HH:mm", CultureInfo.InvariantCulture);
        }

        var hour = time.Hour % 12;
        if (hour == 0)
        {
            hour = 12;
        }

        return string.Format(CultureInfo.InvariantCulture, "{0}:{1:00}", hour, time.Minute);
    }
}
