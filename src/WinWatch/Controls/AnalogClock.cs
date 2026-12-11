using System.Globalization;
using System.Windows;
using System.Windows.Media;
using WinWatch.Core;

namespace WinWatch.Controls;

/// <summary>
/// Renders the analog clock face. Everything scales from the smaller of the element's
/// dimensions, so the widget can be resized freely. The face always uses the light
/// palette from the reference image: dark bezel, light dial, dark grey hands.
/// </summary>
public sealed class AnalogClock : FrameworkElement
{
    /// <summary>Below this widget size the numerals would overlap, so they are omitted.</summary>
    private const double MinSizeForNumerals = 120;

    public static readonly DependencyProperty TimeProperty = DependencyProperty.Register(
        nameof(Time),
        typeof(DateTime),
        typeof(AnalogClock),
        new FrameworkPropertyMetadata(DateTime.Now, FrameworkPropertyMetadataOptions.AffectsRender));

    public DateTime Time
    {
        get => (DateTime)GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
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

        var palette = Palette.Create();
        var center = new Point(width / 2.0, height / 2.0);
        var outerRadius = Math.Min(width, height) / 2.0;
        var bezelWidth = Math.Max(1.0, outerRadius * 0.04);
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

        DrawMinuteStars(dc, center, faceRadius, palette);
        if (Math.Min(width, height) >= MinSizeForNumerals)
        {
            DrawNumerals(dc, center, faceRadius, palette);
        }

        DrawHands(dc, center, faceRadius, palette);
    }

    /// <summary>Minute track of the reference: sixty tiny four-point stars.</summary>
    private void DrawMinuteStars(DrawingContext dc, Point center, double faceRadius, Palette palette)
    {
        var starRadius = Math.Max(1.0, faceRadius * 0.015);
        var trackRadius = faceRadius * 0.935;

        for (var i = 0; i < 60; i++)
        {
            var angle = i * 6.0;
            DrawStar(dc, PointOnCircle(center, trackRadius, angle), starRadius, palette.TickBrush, angle);
        }
    }

    private static void DrawStar(DrawingContext dc, Point centre, double radius, Brush brush, double angle)
    {
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            var inner = radius * 0.32;

            for (var k = 0; k < 8; k++)
            {
                var point = PointOnCircle(centre, k % 2 == 0 ? radius : inner, angle + (k * 45.0));

                if (k == 0)
                {
                    ctx.BeginFigure(point, isFilled: true, isClosed: true);
                }
                else
                {
                    ctx.LineTo(point, false, false);
                }
            }
        }

        dc.DrawGeometry(brush, null, geometry);
    }

    private void DrawNumerals(DrawingContext dc, Point center, double faceRadius, Palette palette)
    {
        var fontSize = Math.Max(8.0, faceRadius * 0.19);
        var typeface = new Typeface(
            new FontFamily("Palatino Linotype"),
            FontStyles.Italic,
            FontWeights.Normal,
            FontStretches.Normal);

        for (var hour = 1; hour <= 12; hour++)
        {
            var angle = hour * 30.0;
            var anchor = PointOnCircle(center, faceRadius * 0.835, angle);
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

        // Breguet hands after the reference: a slender blade of even width, a small hollow
        // ring near the tip whose stroke matches the blade, and a hair-fine point beyond.
        DrawBreguetHand(dc, center, faceRadius, minuteAngle, palette, new HandShape(
            Length: 0.90,
            BladeHalfWidth: 0.010,
            RingCenter: 0.74,
            RingRadius: 0.048,
            NeedleHalfWidth: 0.006,
            Tail: 0.08));

        DrawBreguetHand(dc, center, faceRadius, hourAngle, palette, new HandShape(
            Length: 0.715,
            BladeHalfWidth: 0.012,
            RingCenter: 0.565,
            RingRadius: 0.036,
            NeedleHalfWidth: 0.008,
            Tail: 0.07));

        var capRadius = Math.Max(2.4, faceRadius * 0.040);
        dc.DrawEllipse(palette.CapBrush, null, center, capRadius, capRadius);
    }

    /// <summary>
    /// Draws one Breguet hand: blade from the tail to the ring, a hollow ring whose stroke
    /// matches the blade, and a point that ends in nothing.
    /// </summary>
    private static void DrawBreguetHand(
        DrawingContext dc,
        Point center,
        double faceRadius,
        double angle,
        Palette palette,
        HandShape shape)
    {
        var halfBlade = faceRadius * shape.BladeHalfWidth;
        var halfRing = halfBlade * 0.9;
        var halfNeedle = faceRadius * shape.NeedleHalfWidth;
        var ringRadius = faceRadius * shape.RingRadius;
        var ringCentre = faceRadius * shape.RingCenter;
        var tip = faceRadius * shape.Length;
        var tail = faceRadius * shape.Tail;

        var ringNear = ringCentre - ringRadius;
        var ringFar = ringCentre + ringRadius;

        var blade = new StreamGeometry();
        using (var ctx = blade.Open())
        {
            ctx.BeginFigure(Edge(center, -tail, angle, halfBlade * 0.8), isFilled: true, isClosed: true);
            ctx.LineTo(Edge(center, ringNear, angle, halfRing), false, false);
            ctx.LineTo(Edge(center, ringNear, angle, -halfRing), false, false);
            ctx.LineTo(Edge(center, -tail, angle, -halfBlade * 0.8), false, false);
        }

        var point = new StreamGeometry();
        using (var ctx = point.Open())
        {
            ctx.BeginFigure(Edge(center, ringFar - halfRing, angle, halfNeedle), isFilled: true, isClosed: true);
            ctx.LineTo(Edge(center, tip, angle, 0), false, false);
            ctx.LineTo(Edge(center, ringFar - halfRing, angle, -halfNeedle), false, false);
        }

        var ringPen = new Pen(palette.HandBrush, halfRing * 2.0);

        dc.DrawGeometry(palette.HandBrush, null, blade);
        dc.DrawEllipse(null, ringPen, PointOnCircle(center, ringCentre, angle), ringRadius, ringRadius);
        dc.DrawGeometry(palette.HandBrush, null, point);
    }

    /// <summary>Point at a distance along the hand, shifted sideways by the given offset.</summary>
    private static Point Edge(Point center, double radius, double angleDegrees, double offset)
    {
        var point = PointOnCircle(center, radius, angleDegrees);
        var radians = ((angleDegrees - 90.0) * Math.PI) / 180.0;
        return new Point(
            point.X - (offset * Math.Sin(radians)),
            point.Y + (offset * Math.Cos(radians)));
    }

    /// <summary>All lengths are fractions of the dial radius.</summary>
    private readonly record struct HandShape(
        double Length,
        double BladeHalfWidth,
        double RingCenter,
        double RingRadius,
        double NeedleHalfWidth,
        double Tail);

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

        /// <summary>The single palette: dark bezel, light dial, dark grey hands.</summary>
        public static Palette Create() => new()
        {
            BezelBrush = new SolidColorBrush(Color.FromRgb(0x33, 0x33, 0x33)),
            DialInner = Color.FromRgb(0xF6, 0xF6, 0xF6),
            DialOuter = Color.FromRgb(0xC9, 0xC9, 0xC9),
            TickBrush = Brushes.DimGray,
            NumeralBrush = Brushes.Black,
            HandBrush = Brushes.DimGray,
            CapBrush = Brushes.DimGray,
        };
    }
}
