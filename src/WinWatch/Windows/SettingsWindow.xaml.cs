using System.Windows;
using System.Windows.Input;
using WinWatch.ViewModels;

namespace WinWatch.Windows;

public partial class SettingsWindow : Window
{
    /// <summary>Gap between the widget and this window, in device-independent pixels.</summary>
    private const double OwnerGap = 8.0;

    public SettingsWindow(ClockViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));

        // The window hugs its content; this only keeps it on screen when the work area is
        // tiny (the ScrollViewer inside then takes over).
        MaxHeight = Math.Max(240, SystemParameters.WorkArea.Height * 0.9);

        // There is no Apply/Cancel: every control is bound two-way and applies at once, so
        // Esc (and the title bar) simply close the window.
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape)
            {
                Close();
                e.Handled = true;
            }
        };

        Loaded += (_, _) => PlaceNextToOwner();
    }

    /// <summary>
    /// Sits beside the widget instead of on top of it: the settings apply live, so the
    /// clock has to stay visible while it is open.
    /// </summary>
    private void PlaceNextToOwner()
    {
        if (Owner is null)
        {
            return;
        }

        var work = SystemParameters.WorkArea;
        var height = ActualHeight > 0 ? ActualHeight : 320.0;
        var width = ActualWidth > 0 ? ActualWidth : Width;

        var ownerLeft = Owner.Left;
        var ownerTop = Owner.Top;
        var ownerRight = ownerLeft + (Owner.ActualWidth > 0 ? Owner.ActualWidth : 0);
        var ownerBottom = ownerTop + (Owner.ActualHeight > 0 ? Owner.ActualHeight : 0);

        // Prefer the right side, then the left, then below; always keep it on screen.
        var left = ownerRight + OwnerGap;
        if (left + width > work.Right)
        {
            left = ownerLeft - OwnerGap - width;
        }

        if (left < work.Left)
        {
            left = work.Left;
        }

        var top = ownerTop;
        if (top + height > work.Bottom)
        {
            top = work.Bottom - height;
        }

        if (top < work.Top)
        {
            top = work.Top;
        }

        // If both sides are tight, drop below the widget rather than over it.
        if (left < ownerRight && left + width > ownerLeft && top < ownerBottom && top + height > ownerTop)
        {
            top = ownerBottom + OwnerGap;
            if (top + height > work.Bottom)
            {
                top = work.Top;
            }
        }

        Left = left;
        Top = top;
    }
}
