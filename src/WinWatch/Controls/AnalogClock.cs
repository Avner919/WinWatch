using System.Globalization;
using System.Windows;
using System.Windows.Media;
using WinWatch.Core;

namespace WinWatch.Controls;

/// <summary>
/// Renders the analog clock face. Everything scales from the smaller of the element's
/// dimensions, so the widget can be resized freely.
/// </summary>
public sealed class AnalogClock : FrameworkElement
{
    public static readonly DependencyProperty TimeProperty = DependencyProperty.Register(
        nameof(Time),
        typeof(DateTime),
        typeof(AnalogClock),
        new FrameworkPropertyMetadata(DateTime.Now, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ThemeProperty = DependencyProperty.Register(
        nameof(Theme),
        typeof(string),
        typeof(AnalogClock),
        new FrameworkPropertyMetadata("Light", FrameworkPropertyMetadataOptions.AffectsRender));

    public DateTime Time
    {
        get => (DateTime)GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }

    public string Theme
    {
        get => (string)GetValue(ThemeProperty);
        set => SetValue(ThemeProperty, value);
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);

        var width = ActualWidth;
        var height = ActualHeight;
        if (width <= 1 || height <= 1)
        {
            return;
        }

        var palette = Palette.For(Theme);
        var center = new Point(width / 2.0, height / 2.0);
        var outerRadius = Math.Min(width, height) / 2.0;
        var bezelWidth = Math.Max(2.0, outerRadius * 0.08);
        var faceRadius = outerRadius - bezelWidth;

        dc.DrawEllipse(palette.BezelBrush, null, center, outerRadius, outerRadius);

        var dial = new RadialGradientBrush(palette.DialInner, palette.DialOuter)
        {
            GradientOrigin = new Point(0.42, 0.34),
            Center = new Point(0.5, 0.5),
            RadiusX = 0.62,
            RadiusY = 0.62,
        };
        dc.DrawEllipse(dial, null, center, faceRadius, faceRadius);

        DrawTicks(dc, center, faceRadius, palette);
        DrawNumerals(dc, center, faceRadius, palette);
        DrawHands(dc, center, faceRadius, palette);
    }

    private void DrawTicks(DrawingContext dc, Point center, double faceRadius, Palette palette)
    {
        var minorPen = new Pen(palette.TickBrush, Math.Max(1.0, faceRadius * 0.010));
        var majorPen = new Pen(palette.TickBrush, Math.Max(1.8, faceRadius * 0.020));

        for (var i = 0; i < 60; i++)
        {
            var angle = i * 6.0;
            var isHour = i % 5 == 0;
            var outer = faceRadius * 0.945;
            var inner = isHour ? faceRadius * 0.82 : faceRadius * 0.885;
            dc.DrawLine(
                isHour ? majorPen : minorPen,
                PointOnCircle(center, inner, angle),
                PointOnCircle(center, outer, angle));
        }
    }

    private void DrawNumerals(DrawingContext dc, Point center, double faceRadius, Palette palette)
    {
        var fontSize = Math.Max(8.0, faceRadius * 0.19);
        var typeface = new Typeface(
            new FontFamily("Segoe UI"),
            FontStyles.Normal,
            FontWeights.Normal,
            FontStretches.Normal);

        for (var hour = 1; hour <= 12; hour++)
        {
            var angle = hour * 30.0;
            var anchor = PointOnCircle(center, faceRadius * 0.735, angle);
            var text = new FormattedText(
                hour.ToString(CultureInfo.InvariantCulture),
                CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight,
                typeface,
                fontSize,
                palette.NumeralBrush,
                VisualTreeHelper.GetDpi(this).PixelsPerDip);

            dc.DrawText(text, new Point(anchor.X - (text.Width / 2.0), anchor.Y - (text.Height / 2.0)));
        }
    }

    private void DrawHands(DrawingContext dc, Point center, double faceRadius, Palette palette)
    {
        var minuteAngle = ClockMath.MinuteHandAngle(Time);
        var hourAngle = ClockMath.HourHandAngle(Time);

        var minutePen = new Pen(palette.HandBrush, Math.Max(2.0, faceRadius * 0.026))
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
        };
        var hourPen = new Pen(palette.HandBrush, Math.Max(2.6, faceRadius * 0.040))
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
        };

        dc.DrawLine(
            minutePen,
            PointOnCircle(center, faceRadius * 0.12, minuteAngle + 180.0),
            PointOnCircle(center, faceRadius * 0.87, minuteAngle));

        dc.DrawLine(
            hourPen,
            PointOnCircle(center, faceRadius * 0.10, hourAngle + 180.0),
            PointOnCircle(center, faceRadius * 0.56, hourAngle));

        var capRadius = Math.Max(2.4, faceRadius * 0.040);
        dc.DrawEllipse(palette.CapBrush, null, center, capRadius, capRadius);
    }

    /// <summary>Angle 0 points up (12 o'clock); positive values go clockwise.</summary>
    private static Point PointOnCircle(Point center, double radius, double angleDegrees)
    {
        var radians = ((angleDegrees - 90.0) * Math.PI) / 180.0;
        return new Point(
            center.X + (radius * Math.Cos(radians)),
            center.Y + (radius * Math.Sin(radians)));
    }

    private sealed class Palette
    {
        public Brush BezelBrush { get; init; } = Brushes.Black;

        public Color DialInner { get; init; }

        public Color DialOuter { get; init; }

        public Brush TickBrush { get; init; } = Brushes.Gray;

        public Brush NumeralBrush { get; init; } = Brushes.Black;

        public Brush HandBrush { get; init; } = Brushes.Black;

        public Brush CapBrush { get; init; } = Brushes.Black;

        public static Palette For(string? theme) => (theme ?? "Light") switch
        {
            "Dark" => new Palette
            {
                BezelBrush = new SolidColorBrush(Color.FromRgb(0x1E, 0x1E, 0x20)),
                DialInner = Color.FromRgb(0x3C, 0x3C, 0x40),
                DialOuter = Color.FromRgb(0x1C, 0x1C, 0x1E),
                TickBrush = Brushes.Gainsboro,
                NumeralBrush = Brushes.WhiteSmoke,
                HandBrush = Brushes.White,
                CapBrush = Brushes.White,
            },
            "Neon" => new Palette
            {
                BezelBrush = new SolidColorBrush(Color.FromRgb(0x0E, 0x04, 0x1E)),
                DialInner = Color.FromRgb(0x18, 0x08, 0x2E),
                DialOuter = Color.FromRgb(0x05, 0x02, 0x10),
                TickBrush = new SolidColorBrush(Color.FromRgb(0x00, 0xF0, 0xFF)),
                NumeralBrush = new SolidColorBrush(Color.FromRgb(0x00, 0xF0, 0xFF)),
                HandBrush = new SolidColorBrush(Color.FromRgb(0xFF, 0x2D, 0x95)),
                CapBrush = new SolidColorBrush(Color.FromRgb(0xFF, 0x2D, 0x95)),
            },
            _ => new Palette
            {
                BezelBrush = new SolidColorBrush(Color.FromRgb(0x33, 0x33, 0x33)),
                DialInner = Color.FromRgb(0xF6, 0xF6, 0xF6),
                DialOuter = Color.FromRgb(0xC9, 0xC9, 0xC9),
                TickBrush = Brushes.DimGray,
                NumeralBrush = Brushes.Black,
                HandBrush = Brushes.DimGray,
                CapBrush = Brushes.DimGray,
            },
        };
    }
}
