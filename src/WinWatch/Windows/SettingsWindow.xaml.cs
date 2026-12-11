using System.Windows;
using WinWatch.ViewModels;

namespace WinWatch.Windows;

public partial class SettingsWindow : Window
{
    public SettingsWindow(ClockViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
    }

    private void Done_Click(object sender, RoutedEventArgs e) => Close();
}
