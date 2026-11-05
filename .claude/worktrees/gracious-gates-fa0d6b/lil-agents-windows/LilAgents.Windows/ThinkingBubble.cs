using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace LilAgents.Windows;

public class ThinkingBubble
{
    private readonly Window _window;
    private readonly Border _border;
    private readonly TextBlock _text;

    public double Width  => _window.Width;
    public double Height => _window.Height;

    public ThinkingBubble()
    {
        _text = new TextBlock
        {
            FontSize = 11,
            Foreground = new SolidColorBrush(Color.FromArgb(200, 150, 150, 150)),
            VerticalAlignment = VerticalAlignment.Center,
            Padding = new Thickness(10, 4, 10, 4),
        };

        _border = new Border
        {
            Background = new SolidColorBrush(Color.FromArgb(220, 30, 30, 30)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(160, 255, 100, 0)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Child = _text,
        };

        _window = new Window
        {
            AllowsTransparency = true,
            WindowStyle = WindowStyle.None,
            Background = Brushes.Transparent,
            ShowInTaskbar = false,
            Topmost = true,
            ResizeMode = ResizeMode.NoResize,
            SizeToContent = SizeToContent.WidthAndHeight,
            Content = _border,
            Opacity = 0,
        };
    }

    public void Show(string text, bool isCompletion)
    {
        _text.Text = text;
        if (isCompletion)
        {
            _text.Foreground = new SolidColorBrush(Color.FromArgb(255, 80, 200, 80));
            _border.BorderBrush = new SolidColorBrush(Color.FromArgb(160, 80, 200, 80));
        }
        else
        {
            _text.Foreground = new SolidColorBrush(Color.FromArgb(200, 150, 150, 150));
            _border.BorderBrush = new SolidColorBrush(Color.FromArgb(160, 255, 100, 0));
        }

        if (!_window.IsVisible)
            _window.Show();

        var anim = new DoubleAnimation(1, TimeSpan.FromMilliseconds(200));
        _window.BeginAnimation(UIElement.OpacityProperty, anim);
    }

    public void Hide()
    {
        var anim = new DoubleAnimation(0, TimeSpan.FromMilliseconds(200));
        anim.Completed += (_, _) => { if (_window.Opacity == 0) _window.Hide(); };
        _window.BeginAnimation(UIElement.OpacityProperty, anim);
    }

    public void SetPosition(double x, double y)
    {
        _window.Left = x;
        _window.Top  = y;
    }
}
