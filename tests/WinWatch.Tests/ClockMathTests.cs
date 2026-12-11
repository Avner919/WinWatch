using WinWatch.Core;
using Xunit;

namespace WinWatch.Tests;

public sealed class ClockMathTests
{
    private static DateTime At(int hour, int minute, int second = 0) =>
        new(2026, 12, 11, hour, minute, second);

    [Fact]
    public void Constants_match_a_twelve_hour_face()
    {
        Assert.Equal(6.0, ClockMath.DegreesPerMinute);
        Assert.Equal(30.0, ClockMath.DegreesPerHour);
    }

    [Fact]
    public void Minute_hand_points_up_at_the_full_hour()
    {
        Assert.Equal(0.0, ClockMath.MinuteHandAngle(At(3, 0)), 9);
    }

    [Fact]
    public void Minute_hand_points_right_at_a_quarter_past()
    {
        Assert.Equal(90.0, ClockMath.MinuteHandAngle(At(3, 15)), 9);
    }

    [Fact]
    public void Minute_hand_sweeps_smoothly_with_seconds()
    {
        Assert.Equal(3.0, ClockMath.MinuteHandAngle(At(12, 0, 30)), 9);
        Assert.Equal(90.5, ClockMath.MinuteHandAngle(At(12, 15, 5)), 9);
    }

    [Fact]
    public void Hour_hand_points_right_at_three_oclock()
    {
        Assert.Equal(90.0, ClockMath.HourHandAngle(At(3, 0)), 9);
    }

    [Fact]
    public void Hour_hand_sits_between_hours_at_half_past_six()
    {
        Assert.Equal(195.0, ClockMath.HourHandAngle(At(6, 30)), 9);
    }

    [Fact]
    public void Hour_hand_folds_minutes_and_seconds_in()
    {
        Assert.Equal(15.0, ClockMath.HourHandAngle(At(12, 30)), 9);
        Assert.Equal(15.25, ClockMath.HourHandAngle(At(12, 30, 30)), 9);
    }

    [Theory]
    [InlineData(0, 0.0)]
    [InlineData(12, 0.0)]
    [InlineData(13, 30.0)]
    [InlineData(23, 330.0)]
    public void Hour_hand_wraps_every_twelve_hours(int hour, double expected)
    {
        Assert.Equal(expected, ClockMath.HourHandAngle(At(hour, 0)), 9);
    }
}
