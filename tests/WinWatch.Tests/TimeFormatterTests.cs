using WinWatch.Core;
using Xunit;

namespace WinWatch.Tests;

public sealed class TimeFormatterTests
{
    private static DateTime At(int hour, int minute, int second = 0) =>
        new(2026, 12, 11, hour, minute, second);

    [Theory]
    [InlineData(0, 0, "00:00")]
    [InlineData(9, 7, "09:07")]
    [InlineData(13, 5, "13:05")]
    [InlineData(23, 59, "23:59")]
    public void Twenty_four_hour_clock_pads_hours_and_minutes(int hour, int minute, string expected)
    {
        Assert.Equal(expected, TimeFormatter.Format(At(hour, minute), use24Hour: true));
    }

    [Theory]
    [InlineData(0, 0, "12:00")]
    [InlineData(0, 30, "12:30")]
    [InlineData(11, 59, "11:59")]
    [InlineData(12, 0, "12:00")]
    [InlineData(13, 5, "1:05")]
    [InlineData(23, 59, "11:59")]
    public void Twelve_hour_clock_shows_a_twelve_at_midnight_and_noon(int hour, int minute, string expected)
    {
        Assert.Equal(expected, TimeFormatter.Format(At(hour, minute), use24Hour: false));
    }

    [Fact]
    public void Seconds_never_appear_on_the_digital_face()
    {
        Assert.Equal("13:05", TimeFormatter.Format(At(13, 5, 59), use24Hour: true));
        Assert.Equal("1:05", TimeFormatter.Format(At(13, 5, 59), use24Hour: false));
    }
}
