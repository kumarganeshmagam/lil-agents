using H.NotifyIcon;
using LilAgents.Core;
using LilAgents.Windows.Themes;
using System.Windows;
using System.Windows.Controls;

namespace LilAgents.Windows;

public class SystemTray : IDisposable
{
    private readonly TaskbarIcon _trayIcon;
    private readonly MainController _controller;
    private readonly AppSettings _settings;

    public SystemTray(MainController controller, AppSettings settings)
    {
        _controller = controller;
        _settings = settings;

        _trayIcon = new TaskbarIcon
        {
            ToolTipText = "lil-agents",
            ContextMenu = BuildContextMenu(),
        };

        // Generate a simple icon programmatically
        _trayIcon.Icon = CreateIcon();
    }

    private ContextMenu BuildContextMenu()
    {
        var menu = new ContextMenu();

        // Theme submenu
        var themeItem = new MenuItem { Header = "Theme" };
        foreach (var theme in PopoverTheme.AllThemes)
        {
            var t = theme;
            var item = new MenuItem
            {
                Header = t.Name,
                IsChecked = _settings.Theme.Name == t.Name
            };
            item.Click += (_, _) =>
            {
                _settings.Theme = t;
                _settings.Save();
                RefreshChecks(menu);
            };
            themeItem.Items.Add(item);
        }
        menu.Items.Add(themeItem);

        menu.Items.Add(new Separator());

        // Bruce submenu
        menu.Items.Add(BuildCharacterMenu("Bruce"));

        // Jazz submenu
        menu.Items.Add(BuildCharacterMenu("Jazz"));

        menu.Items.Add(new Separator());

        // Visibility toggles
        var bruceVisible = new MenuItem { Header = "Show Bruce", IsCheckable = true, IsChecked = true };
        bruceVisible.Click += (_, _) =>
            _controller.SetCharacterVisible("Bruce", bruceVisible.IsChecked);
        menu.Items.Add(bruceVisible);

        var jazzVisible = new MenuItem { Header = "Show Jazz", IsCheckable = true, IsChecked = true };
        jazzVisible.Click += (_, _) =>
            _controller.SetCharacterVisible("Jazz", jazzVisible.IsChecked);
        menu.Items.Add(jazzVisible);

        menu.Items.Add(new Separator());

        var quit = new MenuItem { Header = "Quit lil-agents" };
        quit.Click += (_, _) => Application.Current.Shutdown();
        menu.Items.Add(quit);

        return menu;
    }

    private MenuItem BuildCharacterMenu(string name)
    {
        var charMenu = new MenuItem { Header = name };

        // Provider submenu
        var providerMenu = new MenuItem { Header = "Provider" };
        foreach (var kind in Enum.GetValues<AgentProviderKind>())
        {
            var k = kind;
            var isAvailable = AgentProvider.IsAvailable(k);
            var item = new MenuItem
            {
                Header = AgentProvider.DisplayName(k) + (isAvailable ? "" : " (not installed)"),
                IsEnabled = isAvailable,
            };
            item.Click += (_, _) => _controller.UpdateCharacterProvider(name, k);
            providerMenu.Items.Add(item);
        }
        charMenu.Items.Add(providerMenu);

        // Size submenu
        var sizeMenu = new MenuItem { Header = "Size" };
        foreach (var size in Enum.GetValues<CharacterSize>())
        {
            var s = size;
            var item = new MenuItem { Header = s.DisplayName() };
            item.Click += (_, _) => _controller.UpdateCharacterSize(name, s);
            sizeMenu.Items.Add(item);
        }
        charMenu.Items.Add(sizeMenu);

        return charMenu;
    }

    private static void RefreshChecks(ContextMenu menu)
    {
        // Theme checks are rebuilt on next open — lightweight approach
    }

    private static System.Drawing.Icon CreateIcon()
    {
        // Create a simple 16x16 icon with a colored square
        using var bmp = new System.Drawing.Bitmap(16, 16);
        using var g = System.Drawing.Graphics.FromImage(bmp);
        g.Clear(System.Drawing.Color.Transparent);
        g.FillEllipse(System.Drawing.Brushes.Orange, 2, 2, 12, 12);
        var hIcon = bmp.GetHicon();
        return System.Drawing.Icon.FromHandle(hIcon);
    }

    public void Dispose() => _trayIcon.Dispose();
}
