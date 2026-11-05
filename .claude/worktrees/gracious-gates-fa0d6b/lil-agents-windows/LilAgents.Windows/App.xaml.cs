using System.Windows;

namespace LilAgents.Windows;

public partial class App : Application
{
    private MainController? _controller;
    private SystemTray? _tray;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var settings = AppSettings.Load();
        _controller = new MainController(settings);
        _tray = new SystemTray(_controller, settings);

        await _controller.StartAsync();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _controller?.Stop();
        _tray?.Dispose();
        base.OnExit(e);
    }
}
