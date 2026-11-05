using LilAgents.Core;
using LilAgents.Windows.Themes;
using System.Media;
using System.Windows;

namespace LilAgents.Windows;

public class WalkerCharacter
{
    // Video dimensions (same as macOS source)
    private const double VideoWidth  = 1080;
    private const double VideoHeight = 1920;

    public string Name { get; }
    public string VideoName { get; }
    public CharacterSize Size { get; set; } = CharacterSize.Large;
    public AgentProviderKind Provider { get; set; } = AgentProviderKind.Claude;

    public double DisplayHeight => Size.Height();
    public double DisplayWidth  => DisplayHeight * (VideoWidth / VideoHeight);

    // Walk timing (matching Swift values)
    public double VideoDuration = 10.0;
    public double AccelStart    = 3.0;
    public double FullSpeedStart = 3.75;
    public double DecelStart    = 8.0;
    public double WalkStop      = 8.5;
    public double WalkAmountMin = 0.4;
    public double WalkAmountMax = 0.65;
    public double YOffset       = 0;
    public double FlipXOffset   = 0;

    // Walk state
    public double PositionProgress = 0.0;
    public bool IsWalking  = false;
    public bool IsPaused   = true;
    public double PauseEndTime = 0;
    public bool GoingRight = true;
    public double WalkStartPos = 0;
    public double WalkEndPos   = 0;
    public double WalkStartPixel = 0;
    public double WalkEndPixel   = 0;
    public double WalkStartTime  = 0;

    // Popover state
    public bool IsIdleForPopover = false;
    public bool IsOnboarding     = false;
    public IAgentSession? Session;
    public TerminalWindow? PopoverWindow;
    public ThinkingBubble? Bubble;
    public string CurrentPhrase = "";
    public bool ShowingCompletion = false;
    public double CompletionBubbleExpiry = 0;

    public CharacterWindow Window { get; }
    public MainController? Controller;

    private static readonly string[] ThinkingPhrases =
    [
        "hmm...", "thinking...", "one sec...", "on it", "let me check",
        "processing...", "figuring it out", "almost there...", "calculating...",
        "analyzing...", "searching...", "working on it", "hold on...",
        "just a moment", "computing...", "scanning...", "reading...",
        "checking...", "parsing...", "loading...", "wait...", "..."
    ];

    private static readonly Random _rng = new();

    public WalkerCharacter(string videoName, string name)
    {
        VideoName = videoName;
        Name = name;
        Window = new CharacterWindow();
        Window.CharacterClicked += OnCharacterClicked;
    }

    public void Setup(string videoPath)
    {
        Window.Width  = DisplayWidth;
        Window.Height = DisplayHeight;
        Window.Show();
        Window.LoadVideo(videoPath);
    }

    public void Update(double dockX, double dockWidth, double dockBaseY)
    {
        if (IsIdleForPopover) return;

        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;

        if (IsPaused && now >= PauseEndTime)
            StartWalk(dockX, dockWidth);

        if (IsWalking)
        {
            var elapsed = now - WalkStartTime;
            if (elapsed >= VideoDuration)
            {
                EnterPause(now);
            }
            else
            {
                var t = elapsed / VideoDuration;
                var x = LerpPosition(t, WalkStartPixel, WalkEndPixel);
                var screenX = x - DisplayWidth / 2 + FlipXOffset;
                var screenY = dockBaseY + YOffset;

                Window.Left = screenX;
                Window.Top  = screenY;

                if (GoingRight)
                    Window.RenderTransform = System.Windows.Media.Transform.Identity;
                else
                {
                    Window.RenderTransformOrigin = new Point(0.5, 0.5);
                    Window.RenderTransform = new System.Windows.Media.ScaleTransform(-1, 1);
                }
            }
        }

        UpdateBubblePosition();
    }

    private void StartWalk(double dockX, double dockWidth)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;
        var walkFraction = WalkAmountMin + _rng.NextDouble() * (WalkAmountMax - WalkAmountMin);
        var travelPixels = dockWidth * walkFraction;

        GoingRight = _rng.NextDouble() > 0.5;
        var center = dockX + dockWidth / 2 + (_rng.NextDouble() - 0.5) * dockWidth * 0.3;

        WalkStartPixel = GoingRight ? center - travelPixels / 2 : center + travelPixels / 2;
        WalkEndPixel   = GoingRight ? center + travelPixels / 2 : center - travelPixels / 2;
        WalkStartTime  = now;
        IsWalking = true;
        IsPaused  = false;

        // Fire the thinking bubble after a short delay
        var phrase = ThinkingPhrases[_rng.Next(ThinkingPhrases.Length)];
        CurrentPhrase = phrase;
    }

    private void EnterPause(double now)
    {
        IsWalking = false;
        IsPaused  = true;
        var delay = 5.0 + _rng.NextDouble() * 8.0;
        PauseEndTime = now + delay;

        if (ShowingCompletion && now < CompletionBubbleExpiry)
            return;
        Bubble?.Hide();
    }

    private static double LerpPosition(double t, double from, double to)
    {
        // Piecewise easing (matching Swift accelStart/decelStart timing as fraction of total)
        // t = 0..1 over VideoDuration
        var tSec = t; // already 0..1 fraction
        double progress;
        const double a = 0.3, b = 0.375, c = 0.8, d = 0.85;

        if (tSec < a)
            progress = EaseIn(tSec / a) * a;
        else if (tSec < b)
            progress = a + (tSec - a);
        else if (tSec < c)
            progress = b + (tSec - b);
        else if (tSec < d)
            progress = c + EaseOut((tSec - c) / (d - c)) * (d - c);
        else
            progress = d;

        return from + (to - from) * (progress / d);
    }

    private static double EaseIn(double t) => t * t;
    private static double EaseOut(double t) => 1 - (1 - t) * (1 - t);

    private void UpdateBubblePosition()
    {
        if (Bubble is null) return;
        Bubble.SetPosition(
            Window.Left + DisplayWidth / 2 - Bubble.Width / 2,
            Window.Top - Bubble.Height - 4);
    }

    public void ShowBubble(string text, bool isCompletion)
    {
        Bubble ??= new ThinkingBubble();
        Bubble.Show(text, isCompletion);
        UpdateBubblePosition();
    }

    public void PlayCompletionSound()
    {
        try
        {
            var sounds = new[] {
                "ping-aa", "ping-bb", "ping-cc", "ping-dd",
                "ping-ee", "ping-ff", "ping-gg", "ping-hh"
            };
            var name = sounds[_rng.Next(sounds.Length)];
            var path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Sounds", name + ".mp3");
            if (System.IO.File.Exists(path))
            {
                // Use WMP via COM for MP3 (SoundPlayer only supports WAV)
                PlayMp3Async(path);
            }
        }
        catch { }
    }

    private static void PlayMp3Async(string path) =>
        Task.Run(() =>
        {
            try
            {
                // MediaPlayer must be used on a thread with Dispatcher; play via Application dispatcher
                Application.Current.Dispatcher.Invoke(() =>
                {
                    var player = new System.Windows.Media.MediaPlayer();
                    player.Open(new Uri(path, UriKind.Absolute));
                    player.Play();
                    // Dispose after track ends (approximate)
                    Task.Delay(5000).ContinueWith(_ =>
                        Application.Current.Dispatcher.Invoke(() => player.Close()));
                });
            }
            catch { }
        });

    private void OnCharacterClicked(object? sender, EventArgs e)
    {
        if (IsOnboarding)
        {
            Controller?.CompleteOnboarding();
            return;
        }
        OpenPopover();
    }

    public void OpenPopover()
    {
        if (PopoverWindow?.IsVisible == true)
        {
            PopoverWindow.Close();
            PopoverWindow = null;
            return;
        }

        IsIdleForPopover = true;
        Window.SetClickThrough(false);

        if (Session is null || !Session.IsRunning)
        {
            Session = AgentProvider.CreateSession(Provider);
            WireSession();
            Session.Start();
        }

        var settings = AppSettings.Load();
        PopoverWindow = new TerminalWindow(Name, Provider, settings.Theme, Session);
        PopoverWindow.Closed += (_, _) =>
        {
            IsIdleForPopover = false;
            Window.SetClickThrough(true);
        };
        PopoverWindow.ProviderChanged += OnProviderChanged;

        PositionPopover();
        PopoverWindow.Show();
    }

    private void PositionPopover()
    {
        if (PopoverWindow is null) return;
        var x = Window.Left + DisplayWidth / 2 - PopoverWindow.Width / 2;
        var y = Window.Top - PopoverWindow.Height - 8;
        var screenWidth = SystemParameters.PrimaryScreenWidth;
        x = Math.Max(8, Math.Min(x, screenWidth - PopoverWindow.Width - 8));
        y = Math.Max(8, y);
        PopoverWindow.Left = x;
        PopoverWindow.Top  = y;
    }

    private void WireSession()
    {
        if (Session is null) return;
        Session.OnText += text =>
        {
            Application.Current.Dispatcher.Invoke(() => PopoverWindow?.AppendText(text));
        };
        Session.OnError += err =>
        {
            Application.Current.Dispatcher.Invoke(() => PopoverWindow?.AppendError(err));
        };
        Session.OnToolUse += (tool, input) =>
        {
            Application.Current.Dispatcher.Invoke(() => PopoverWindow?.AppendToolUse(tool, input));
            ShowBubble(tool.ToLower() + "...", false);
        };
        Session.OnToolResult += (summary, isError) =>
        {
            Application.Current.Dispatcher.Invoke(() => PopoverWindow?.AppendToolResult(summary, isError));
        };
        Session.OnTurnComplete += () =>
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                PopoverWindow?.OnTurnComplete();
                ShowBubble("done!", true);
                PlayCompletionSound();
                CompletionBubbleExpiry =
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0 + 3;
            });
        };
        Session.OnProcessExit += () =>
        {
            Application.Current.Dispatcher.Invoke(() => PopoverWindow?.OnSessionDisconnected());
        };
    }

    private void OnProviderChanged(object? sender, AgentProviderKind newProvider)
    {
        Provider = newProvider;
        Session?.Terminate();
        Session = null;
        if (PopoverWindow is not null)
        {
            Session = AgentProvider.CreateSession(Provider);
            WireSession();
            Session.Start();
            PopoverWindow.UpdateProvider(Provider, Session);
        }
        var s = AppSettings.Load();
        if (Name == "Bruce") s.BruceProviderKind = newProvider;
        else s.JazzProviderKind = newProvider;
        s.Save();
    }

    public void SetVisible(bool visible)
    {
        if (visible) Window.Show();
        else
        {
            Window.Hide();
            PopoverWindow?.Close();
            Bubble?.Hide();
        }
    }
}
