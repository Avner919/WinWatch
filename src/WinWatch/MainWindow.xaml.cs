using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using WinWatch.Core;
using WinWatch.ViewModels;
using WinWatch.Windows;

namespace WinWatch;

public partial class MainWindow : Window
{
    /// <summary>The widest text the digital face can show; the font is fitted to it.</summary>
    private const string WidestTimeText = "23:59";

    /// <summary>Breathing room around the digits, in device-independent pixels.</summary>
    private const double DigitalAirTop = 2.0;
    private const double DigitalAirBottom = 4.0;

    private static readonly Typeface DigitalTypeface = Typography.DigitTypeface;

    private readonly SettingsStore _store;
    private readonly ClockViewModel _viewModel;
    private readonly DispatcherTimer _timer;

    public MainWindow()
    {
        InitializeComponent();

        // One source of truth for the digits: the same typeface object is used both for
        // measuring the card and for the visible text.
        DigitalView.FontFamily = Typography.Digits;

        _store = new SettingsStore(SettingsStore.DefaultPath);
        _viewModel = new ClockViewModel(_store.Load());
        DataContext = _viewModel;
        _viewModel.PropertyChanged += ViewModel_PropertyChanged;

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) => _viewModel.CurrentTime = DateTime.Now;
        _timer.Start();

        Loaded += MainWindow_Loaded;
        Closed += (_, _) => SaveSettings();
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        ApplyWindowSize();
        ApplyWindowOpacity();
        Topmost = _viewModel.AlwaysOnTop;
        RestorePosition();
        _viewModel.CurrentTime = DateTime.Now;
    }

    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ClockViewModel.WindowSize):
            case nameof(ClockViewModel.IsAnalog):
                ApplyWindowSize();
                break;
            case nameof(ClockViewModel.Opacity):
                ApplyWindowOpacity();
                break;
            case nameof(ClockViewModel.AlwaysOnTop):
                Topmost = _viewModel.AlwaysOnTop;
                break;
        }
    }

    /// <summary>
    /// The analog face is square; the digital face is a wide card that hugs the digits, so
    /// its height comes from the ink the digits actually paint, not from the font line box.
    /// </summary>
    private void ApplyWindowSize()
    {
        var size = _viewModel.WindowSize;
        Width = size;

        if (_viewModel.IsAnalog)
        {
            Height = size;
            return;
        }

        var fontSize = FitDigitalFontSize(size);
        DigitalView.FontSize = fontSize;
        DigitalFrame.CornerRadius = new CornerRadius(Math.Max(2.0, Math.Round(size * 0.05)));

        var (inkHeight, inkTop) = MeasureDigitInk(fontSize);

        // Top-align the line box and pull it up by the gap above the painted digits, so the
        // top gap is exactly DigitalAirTop and the bottom one is DigitalAirBottom.
        DigitalView.Margin = new Thickness(0, DigitalAirTop - inkTop, 0, 0);
        Height = Math.Ceiling(inkHeight + DigitalAirTop + DigitalAirBottom);
    }

    /// <summary>
    /// Picks the largest font that still fits the widest possible time in the card, leaving
    /// room for the rounded corners, so the digits never touch the edge and the font does
    /// not jump when the hour changes.
    /// </summary>
    private static double FitDigitalFontSize(double width)
    {
        const double referenceSize = 100.0;
        const double widthUsage = 0.84;

        var formatted = CreateDigitalText(WidestTimeText, referenceSize);
        var ratio = formatted.WidthIncludingTrailingWhitespace / referenceSize;
        return Math.Clamp(width * widthUsage / ratio, 9, 240);
    }

    /// <summary>
    /// Returns the height of the painted digits and how far they start below the line box
    /// top, so the card can hug the ink instead of the font's ascender/descender padding.
    /// </summary>
    private static (double InkHeight, double InkTop) MeasureDigitInk(double fontSize)
    {
        var formatted = CreateDigitalText(WidestTimeText, fontSize);
        var ink = formatted.BuildGeometry(new Point(0, 0)).Bounds;
        return (ink.Height, ink.Top);
    }

    private static FormattedText CreateDigitalText(string text, double fontSize) => new(
        text,
        CultureInfo.InvariantCulture,
        FlowDirection.LeftToRight,
        DigitalTypeface,
        fontSize,
        Brushes.Black,
        1.0);

    private void ApplyWindowOpacity() => Opacity = _viewModel.Opacity;

    private void RestorePosition()
    {
        var work = SystemParameters.WorkArea;
        var width = double.IsNaN(Width) ? _viewModel.WindowSize : Width;
        var height = double.IsNaN(Height) ? _viewModel.WindowSize : Height;

        var left = _viewModel.WindowLeft ?? (work.Right - width - 24);
        var top = _viewModel.WindowTop ?? (work.Top + 24);

        Left = Math.Clamp(left, work.Left, Math.Max(work.Left, work.Right - width));
        Top = Math.Clamp(top, work.Top, Math.Max(work.Top, work.Bottom - height));
    }

    private void SaveSettings()
    {
        try
        {
            _viewModel.WindowLeft = Left;
            _viewModel.WindowTop = Top;
            _store.Save(_viewModel.ToSettings());
        }
        catch
        {
            // Saving settings is best effort; never let it take the widget down on exit.
        }
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left)
        {
            return;
        }

        DragMove();

        // Remember the new place right away, so a crash cannot lose it.
        SaveSettings();
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var window = new SettingsWindow(_viewModel) { Owner = this };
        window.ShowDialog();
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();
}

