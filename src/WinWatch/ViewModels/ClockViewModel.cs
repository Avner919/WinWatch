using System.ComponentModel;
using System.Runtime.CompilerServices;
using WinWatch.Core;

namespace WinWatch.ViewModels;

/// <summary>
/// Drives the widget window and the settings window. Holds the live clock value and a
/// flattened, bindable view over <see cref="WidgetSettings"/>.
/// </summary>
public sealed class ClockViewModel : INotifyPropertyChanged
{
    private DateTime _currentTime = DateTime.Now;
    private bool _isAnalog;
    private bool _use24Hour;
    private double _opacity;
    private double _windowWidth;
    private double _windowHeight;
    private double? _windowLeft;
    private double? _windowTop;
    private bool _alwaysOnTop;
    private string _theme;

    public ClockViewModel(WidgetSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        _isAnalog = settings.IsAnalog;
        _use24Hour = settings.Use24Hour;
        _opacity = Clamp(settings.Opacity, 0.2, 1.0);
        _windowWidth = Clamp(settings.WindowWidth, 160, 800);
        _windowHeight = Clamp(settings.WindowHeight, 160, 800);
        _windowLeft = settings.WindowLeft;
        _windowTop = settings.WindowTop;
        _alwaysOnTop = settings.AlwaysOnTop;
        _theme = string.IsNullOrWhiteSpace(settings.Theme) ? "Light" : settings.Theme;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public DateTime CurrentTime
    {
        get => _currentTime;
        set
        {
            if (_currentTime == value)
            {
                return;
            }

            _currentTime = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TimeText));
        }
    }

    public string TimeText => TimeFormatter.Format(_currentTime, _use24Hour);

    public bool IsAnalog
    {
        get => _isAnalog;
        set
        {
            if (Set(ref _isAnalog, value))
            {
                OnPropertyChanged(nameof(IsDigital));
                OnPropertyChanged(nameof(FaceIndex));
            }
        }
    }

    public bool IsDigital => !_isAnalog;

    /// <summary>0 = digital, 1 = analog. Bound to the face picker.</summary>
    public int FaceIndex
    {
        get => _isAnalog ? 1 : 0;
        set => IsAnalog = value == 1;
    }

    public bool Use24Hour
    {
        get => _use24Hour;
        set
        {
            if (Set(ref _use24Hour, value))
            {
                OnPropertyChanged(nameof(TimeText));
            }
        }
    }

    public double Opacity
    {
        get => _opacity;
        set
        {
            if (Set(ref _opacity, Clamp(value, 0.2, 1.0)))
            {
                OnPropertyChanged(nameof(OpacityText));
            }
        }
    }

    public string OpacityText => $"{Math.Round(_opacity * 100)}%";

    public double WindowWidth
    {
        get => _windowWidth;
        set
        {
            if (Set(ref _windowWidth, Clamp(value, 160, 800)))
            {
                OnPropertyChanged(nameof(WindowWidthText));
            }
        }
    }

    public string WindowWidthText => $"{Math.Round(_windowWidth)} px";

    public double WindowHeight
    {
        get => _windowHeight;
        set
        {
            if (Set(ref _windowHeight, Clamp(value, 160, 800)))
            {
                OnPropertyChanged(nameof(WindowHeightText));
            }
        }
    }

    public string WindowHeightText => $"{Math.Round(_windowHeight)} px";

    public double? WindowLeft
    {
        get => _windowLeft;
        set => Set(ref _windowLeft, value);
    }

    public double? WindowTop
    {
        get => _windowTop;
        set => Set(ref _windowTop, value);
    }

    public bool AlwaysOnTop
    {
        get => _alwaysOnTop;
        set => Set(ref _alwaysOnTop, value);
    }

    public string Theme
    {
        get => _theme;
        set => Set(ref _theme, value);
    }

    public WidgetSettings ToSettings() => new()
    {
        IsAnalog = _isAnalog,
        Use24Hour = _use24Hour,
        Opacity = _opacity,
        WindowWidth = _windowWidth,
        WindowHeight = _windowHeight,
        WindowLeft = _windowLeft,
        WindowTop = _windowTop,
        AlwaysOnTop = _alwaysOnTop,
        Theme = _theme,
    };

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private static double Clamp(double value, double min, double max) =>
        double.IsNaN(value) ? min : Math.Clamp(value, min, max);
}
