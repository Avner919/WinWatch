using System.Threading;
using System.Windows;

namespace WinWatch;

public partial class App : Application
{
    private const string SingleInstanceName = @"Local\WinWatch.SingleInstance";

    private Mutex? _instanceMutex;

    /// <summary>
    /// Refuses to start a second widget: the first copy already owns the tray of the
    /// desktop, and two identical topmost windows would only fight each other.
    /// </summary>
    protected override void OnStartup(StartupEventArgs e)
    {
        _instanceMutex = new Mutex(initiallyOwned: true, SingleInstanceName, out var createdNew);

        if (!createdNew)
        {
            Shutdown();
            return;
        }

        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _instanceMutex?.Dispose();
        _instanceMutex = null;
        base.OnExit(e);
    }
}
