using LilAgents.Core;
using LilAgents.Windows.Themes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace LilAgents.Windows;

public partial class TerminalWindow : Window
{
    private IAgentSession _session;
    private AgentProviderKind _provider;
    private PopoverTheme _theme;
    private string _lastAssistantText = "";
    private bool _isStreaming;

    public event EventHandler<AgentProviderKind>? ProviderChanged;

    public TerminalWindow(string characterName, AgentProviderKind provider,
        PopoverTheme theme, IAgentSession session)
    {
        InitializeComponent();
        _provider = provider;
        _theme = theme;
        _session = session;

        ApplyTheme();
        ReplayHistory();
        Loaded += (_, _) => InputBox.Focus();
    }

    private void ApplyTheme()
    {
        RootBorder.Background = _theme.PopoverBgBrush;
        RootBorder.BorderBrush = _theme.PopoverBorderBrush;
        RootBorder.BorderThickness = new Thickness(_theme.PopoverBorderWidth);
        RootBorder.CornerRadius = new CornerRadius(_theme.PopoverCornerRadius);

        TitleBar.Background = _theme.TitleBarBgBrush;
        TitleText.Foreground = _theme.TitleTextBrush;
        TitleText.FontFamily = new FontFamily(_theme.TitleFontFamily);
        TitleText.FontSize   = _theme.TitleFontSize;
        TitleText.Text       = _theme.TitleString(_provider);

        Separator.Fill = _theme.SeparatorBrush;

        OutputBox.Background = Brushes.Transparent;
        OutputBox.FontFamily = new FontFamily(_theme.FontFamily);
        OutputBox.FontSize   = _theme.FontSize;
        OutputBox.Foreground = _theme.TextPrimaryBrush;

        InputBorder.Background = _theme.InputBgBrush;
        InputBorder.CornerRadius = new CornerRadius(_theme.InputCornerRadius);
        InputBox.FontFamily = new FontFamily(_theme.FontFamily);
        InputBox.FontSize   = _theme.FontSize;
        InputBox.Foreground = _theme.TextPrimaryBrush;

        PlaceholderText.Text = AgentProvider.InputPlaceholder(_provider);
        PlaceholderText.FontFamily = new FontFamily(_theme.FontFamily);
        PlaceholderText.FontSize   = _theme.FontSize;
        PlaceholderText.Foreground = _theme.TextDimBrush;

        // Dynamic resources for buttons
        Resources["TitleButtonStyle"] = MakeTitleButtonStyle();
        Resources["SendButtonStyle"]  = MakeSendButtonStyle();
    }

    private Style MakeTitleButtonStyle()
    {
        var s = new Style(typeof(Button));
        s.Setters.Add(new Setter(ForegroundProperty, _theme.TitleTextBrush));
        s.Setters.Add(new Setter(BackgroundProperty, Brushes.Transparent));
        s.Setters.Add(new Setter(BorderThicknessProperty, new Thickness(0)));
        s.Setters.Add(new Setter(FontSizeProperty, 14.0));
        s.Setters.Add(new Setter(PaddingProperty, new Thickness(4, 0, 4, 0)));
        s.Setters.Add(new Setter(CursorProperty, Cursors.Hand));
        var ct = new ControlTemplate(typeof(Button));
        var pres = new FrameworkElementFactory(typeof(ContentPresenter));
        pres.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Center);
        pres.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center);
        ct.VisualTree = pres;
        s.Setters.Add(new Setter(TemplateProperty, ct));
        return s;
    }

    private Style MakeSendButtonStyle()
    {
        var s = new Style(typeof(Button));
        s.Setters.Add(new Setter(ForegroundProperty, _theme.AccentBrush));
        s.Setters.Add(new Setter(BackgroundProperty, Brushes.Transparent));
        s.Setters.Add(new Setter(BorderThicknessProperty, new Thickness(0)));
        s.Setters.Add(new Setter(FontSizeProperty, 16.0));
        s.Setters.Add(new Setter(CursorProperty, Cursors.Hand));
        var ct = new ControlTemplate(typeof(Button));
        var pres = new FrameworkElementFactory(typeof(ContentPresenter));
        pres.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Center);
        pres.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center);
        ct.VisualTree = pres;
        s.Setters.Add(new Setter(TemplateProperty, ct));
        return s;
    }

    // MARK: - Message Appending

    private Paragraph NewParagraph(double spaceBefore = 2)
    {
        var p = new Paragraph
        {
            Margin = new Thickness(0, spaceBefore, 0, 0),
            LineHeight = _theme.FontSize * 1.45
        };
        return p;
    }

    public void AppendUserMessage(string text)
    {
        var p = NewParagraph(8);
        p.Inlines.Add(new Run("> " + text)
        {
            Foreground = _theme.AccentBrush,
            FontWeight = FontWeights.Bold,
            FontFamily = new FontFamily(_theme.FontFamily),
            FontSize   = _theme.FontSize,
        });
        AddParagraph(p);
    }

    public void AppendText(string text)
    {
        if (!_isStreaming)
        {
            _isStreaming = true;
            _lastAssistantText = "";
            var p = NewParagraph(4);
            OutputBox.Document.Blocks.Add(p);
        }
        _lastAssistantText += text;
        var last = OutputBox.Document.Blocks.LastBlock as Paragraph;
        last?.Inlines.Add(new Run(text)
        {
            Foreground = _theme.TextPrimaryBrush,
            FontFamily = new FontFamily(_theme.FontFamily),
            FontSize   = _theme.FontSize,
        });
        ScrollToBottom();
    }

    public void AppendError(string text)
    {
        _isStreaming = false;
        var p = NewParagraph(4);
        p.Inlines.Add(new Run(text)
        {
            Foreground = _theme.ErrorBrush,
            FontFamily = new FontFamily(_theme.FontFamily),
            FontSize   = _theme.FontSize,
        });
        AddParagraph(p);
    }

    public void AppendToolUse(string toolName, Dictionary<string, object> input)
    {
        _isStreaming = false;
        var summary = FormatToolSummary(toolName, input);
        var p = NewParagraph(3);
        p.Inlines.Add(new Run($"[{toolName.ToUpper()}] ")
        {
            Foreground = _theme.AccentBrush,
            FontWeight = FontWeights.Bold,
            FontFamily = new FontFamily(_theme.FontFamily),
            FontSize   = _theme.FontSize,
        });
        p.Inlines.Add(new Run(summary)
        {
            Foreground = _theme.TextDimBrush,
            FontFamily = new FontFamily(_theme.FontFamily),
            FontSize   = _theme.FontSize,
        });
        AddParagraph(p);
    }

    public void AppendToolResult(string summary, bool isError)
    {
        var p = NewParagraph(2);
        var label = isError ? "FAIL " : "DONE ";
        p.Inlines.Add(new Run(label)
        {
            Foreground = isError ? _theme.ErrorBrush : _theme.SuccessBrush,
            FontWeight = FontWeights.Bold,
            FontFamily = new FontFamily(_theme.FontFamily),
            FontSize   = _theme.FontSize,
        });
        p.Inlines.Add(new Run(summary)
        {
            Foreground = _theme.TextDimBrush,
            FontFamily = new FontFamily(_theme.FontFamily),
            FontSize   = _theme.FontSize,
        });
        AddParagraph(p);
    }

    public void OnTurnComplete()
    {
        _isStreaming = false;
        SendBtn.IsEnabled = true;
        InputBox.IsEnabled = true;
    }

    public void OnSessionDisconnected()
    {
        _isStreaming = false;
        AppendError("[Session ended. Press ↺ to restart.]");
    }

    public void UpdateProvider(AgentProviderKind provider, IAgentSession session)
    {
        _provider = provider;
        _session = session;
        TitleText.Text = _theme.TitleString(provider);
        PlaceholderText.Text = AgentProvider.InputPlaceholder(provider);
    }

    private void ReplayHistory()
    {
        foreach (var msg in _session.History)
        {
            switch (msg.Role)
            {
                case MessageRole.User:       AppendUserMessage(msg.Text); break;
                case MessageRole.Assistant:  AppendText(msg.Text); _isStreaming = false; break;
                case MessageRole.Error:      AppendError(msg.Text); break;
                case MessageRole.ToolUse:    AppendToolUse(msg.Text, []); break;
                case MessageRole.ToolResult: AppendToolResult(msg.Text, msg.Text.StartsWith("ERROR")); break;
            }
        }
    }

    private void AddParagraph(Paragraph p)
    {
        OutputBox.Document.Blocks.Add(p);
        ScrollToBottom();
    }

    private void ScrollToBottom() =>
        OutputScroll.ScrollToBottom();

    private static string FormatToolSummary(string toolName, Dictionary<string, object> input)
    {
        if (input.TryGetValue("command", out var cmd))  return cmd?.ToString() ?? "";
        if (input.TryGetValue("file_path", out var fp)) return fp?.ToString() ?? "";
        if (input.TryGetValue("pattern", out var pat))  return pat?.ToString() ?? "";
        return string.Join(", ", input.Keys.Take(3));
    }

    // MARK: - Input Handling

    private void InputBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Return && !string.IsNullOrWhiteSpace(InputBox.Text))
        {
            SendMessage();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            Close();
        }
    }

    private void InputBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        PlaceholderText.Visibility = string.IsNullOrEmpty(InputBox.Text)
            ? Visibility.Visible : Visibility.Collapsed;
    }

    private void SendBtn_Click(object sender, RoutedEventArgs e) => SendMessage();

    private void SendMessage()
    {
        var text = InputBox.Text.Trim();
        if (string.IsNullOrEmpty(text)) return;

        if (text.StartsWith('/'))
        {
            HandleSlashCommand(text);
            InputBox.Clear();
            return;
        }

        AppendUserMessage(text);
        InputBox.Clear();
        SendBtn.IsEnabled = false;
        InputBox.IsEnabled = false;
        _session.Send(text);
    }

    private void HandleSlashCommand(string cmd)
    {
        switch (cmd.ToLower().Trim())
        {
            case "/clear":
                OutputBox.Document.Blocks.Clear();
                _session.History.Clear();
                _lastAssistantText = "";
                break;
            case "/copy":
                if (!string.IsNullOrEmpty(_lastAssistantText))
                    Clipboard.SetText(_lastAssistantText);
                break;
            case "/help":
                AppendError("/clear — clear history\n/copy — copy last response\n/help — show this help");
                break;
        }
    }

    // MARK: - Title Bar Buttons

    private void CopyBtn_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(_lastAssistantText))
            Clipboard.SetText(_lastAssistantText);
    }

    private void RefreshBtn_Click(object sender, RoutedEventArgs e)
    {
        _session.Terminate();
        _session = AgentProvider.CreateSession(_provider);
        // Re-wire events through the owning WalkerCharacter (via ProviderChanged pattern)
        _session.OnText += text => Dispatcher.Invoke(() => AppendText(text));
        _session.OnError += err => Dispatcher.Invoke(() => AppendError(err));
        _session.OnTurnComplete += () => Dispatcher.Invoke(OnTurnComplete);
        _session.OnProcessExit += () => Dispatcher.Invoke(OnSessionDisconnected);
        _session.Start();
        AppendError("[Session restarted]");
    }

    private void CloseBtn_Click(object sender, RoutedEventArgs e) => Close();

    private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }
}
