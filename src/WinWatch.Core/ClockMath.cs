namespace WinWatch.Core;

/// <summary>
/// Pure geometry for a clock face. Angle 0 points at 12 o'clock and grows clockwise.
/// </summary>
public static class ClockMath
{
    public const double DegreesPerMinute = 6.0;
    public const double DegreesPerHour = 30.0;

    /// <summary>
    /// Angle of the minute hand. Seconds are folded in so the hand sweeps smoothly.
    /// </summary>
    public static double MinuteHandAngle(DateTime time) =>
        (time.Minute * DegreesPerMinute) + (time.Second * 0.1);

    /// <summary>
    /// Angle of the hour hand. Minutes and seconds are folded in so the hand sits
    /// between two hour marks instead of snapping to the hour.
    /// </summary>
    public static double HourHandAngle(DateTime time) =>
        ((time.Hour % 12) * DegreesPerHour) + (time.Minute * 0.5) + (time.Second * 0.5 / 60.0);
}
