using System.ComponentModel;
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
    private readonly SettingsStore _store;
    private readonly ClockViewModel _viewModel;
    private readonly DispatcherTimer _timer;

    public MainWindow()
    {
        InitializeComponent();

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
        UpdateDigitalForeground();
        _viewModel.CurrentTime = DateTime.Now;
    }

    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ClockViewModel.WindowWidth):
            case nameof(ClockViewModel.WindowHeight):
                ApplyWindowSize();
                break;
            case nameof(ClockViewModel.Opacity):
                ApplyWindowOpacity();
                break;
            case nameof(ClockViewModel.AlwaysOnTop):
                Topmost = _viewModel.AlwaysOnTop;
                break;
            case nameof(ClockViewModel.Theme):
                UpdateDigitalForeground();
                break;
        }
    }

    private void ApplyWindowSize()
    {
        Width = _viewModel.WindowWidth;
        Height = _viewModel.WindowHeight;
        DigitalView.FontSize = Math.Clamp(Height * 0.3, 24, 200);
    }

    private void ApplyWindowOpacity() => Opacity = _viewModel.Opacity;

    private void UpdateDigitalForeground()
    {
        DigitalView.Foreground = _viewModel.Theme switch
        {
            "Dark" => Brushes.WhiteSmoke,
            "Neon" => new SolidColorBrush(Color.FromRgb(0x00, 0xF0, 0xFF)),
            _ => Brushes.Black,
        };
    }

    private void RestorePosition()
    {
        var work = SystemParameters.WorkArea;
        var width = _viewModel.WindowWidth;
        var height = _viewModel.WindowHeight;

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
        if (e.ChangedButton == MouseButton.Left)
        {
            DragMove();
        }
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var window = new SettingsWindow(_viewModel) { Owner = this };
        window.ShowDialog();
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();
}
