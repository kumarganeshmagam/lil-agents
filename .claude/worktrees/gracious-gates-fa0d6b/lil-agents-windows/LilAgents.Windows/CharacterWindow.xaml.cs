using Microsoft.Web.WebView2.Core;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace LilAgents.Windows;

public partial class CharacterWindow : Window
{
    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_TOOLWINDOW  = 0x00000080;
    private const int WS_EX_NOACTIVATE  = 0x08000000;
    private const int WS_EX_TRANSPARENT = 0x00000020;
    private const int WS_EX_LAYERED     = 0x00080000;

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hwnd, int nIndex);
    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hwnd, int nIndex, int dwNewLong);

    public event EventHandler? CharacterClicked;

    private bool _webViewReady;
    private string? _pendingVideoHtml;

    public CharacterWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        MouseLeftButtonDown += (_, _) => CharacterClicked?.Invoke(this, EventArgs.Empty);
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Make the window a tool window (no taskbar button, no Alt+Tab entry)
        // and enable per-pixel transparency via layered window
        var hwnd = new WindowInteropHelper(this).Handle;
        var ex = GetWindowLong(hwnd, GWL_EXSTYLE);
        SetWindowLong(hwnd, GWL_EXSTYLE,
            ex | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE | WS_EX_LAYERED);

        await InitWebView();
    }

    private async Task InitWebView()
    {
        try
        {
            var env = await CoreWebView2Environment.CreateAsync();
            await VideoView.EnsureCoreWebView2Async(env);
            VideoView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            VideoView.CoreWebView2.Settings.IsStatusBarEnabled = false;
            VideoView.CoreWebView2.Settings.AreDevToolsEnabled = false;
            VideoView.DefaultBackgroundColor = System.Drawing.Color.Transparent;
            _webViewReady = true;

            if (_pendingVideoHtml is not null)
            {
                VideoView.NavigateToString(_pendingVideoHtml);
                VideoView.Visibility = Visibility.Visible;
                FallbackCanvas.Visibility = Visibility.Collapsed;
            }
        }
        catch
        {
            // WebView2 not available — stay on fallback canvas
        }
    }

    public void LoadVideo(string videoUri)
    {
        var html = BuildVideoHtml(videoUri);
        if (_webViewReady)
        {
            VideoView.NavigateToString(html);
            VideoView.Visibility = Visibility.Visible;
            FallbackCanvas.Visibility = Visibility.Collapsed;
        }
        else
        {
            _pendingVideoHtml = html;
        }
    }

    private static string BuildVideoHtml(string videoUri) => $"""
        <!DOCTYPE html>
        <html style="margin:0;padding:0;background:transparent;overflow:hidden">
        <body style="margin:0;padding:0;background:transparent;overflow:hidden;width:100%;height:100%">
        <video id="v" autoplay loop muted playsinline
               style="width:100%;height:100%;object-fit:contain;background:transparent"
               src="{videoUri}">
        </video>
        </body></html>
        """;

    /// <summary>Make the character window click-through (during idle walk).</summary>
    public void SetClickThrough(bool clickThrough)
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        if (hwnd == IntPtr.Zero) return;
        var ex = GetWindowLong(hwnd, GWL_EXSTYLE);
        if (clickThrough)
            SetWindowLong(hwnd, GWL_EXSTYLE, ex | WS_EX_TRANSPARENT);
        else
            SetWindowLong(hwnd, GWL_EXSTYLE, ex & ~WS_EX_TRANSPARENT);
    }

    public void SetZOrder(int zIndex)
    {
        // Higher zIndex = rendered on top; we use SetWindowPos ordering
        // handled by MainController via Topmost toggling on sorted list
    }
}
