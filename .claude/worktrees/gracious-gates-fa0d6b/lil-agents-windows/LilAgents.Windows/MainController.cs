using LilAgents.Core;
using System.Windows;
using System.Windows.Media;

namespace LilAgents.Windows;

public class MainController
{
    public List<WalkerCharacter> Characters { get; } = [];
    private readonly AppSettings _settings;
    private bool _isRunning;

    public MainController(AppSettings settings)
    {
        _settings = settings;
    }

    public async Task StartAsync()
    {
        // Provider detection
        await AgentProvider.DetectAvailableProvidersAsync();

        var bruce = new WalkerCharacter("walk-bruce-01", "Bruce");
        var jazz  = new WalkerCharacter("walk-jazz-01",  "Jazz");

        // Restore per-character settings
        bruce.Provider = _settings.BruceProviderKind;
        jazz.Provider  = _settings.JazzProviderKind;
        bruce.Size = _settings.BruceSizeEnum;
        jazz.Size  = _settings.JazzSizeEnum;

        // Walk timing (same as Swift source)
        bruce.AccelStart    = 3.0;  bruce.FullSpeedStart = 3.75;
        bruce.DecelStart    = 8.0;  bruce.WalkStop       = 8.5;
        bruce.WalkAmountMin = 0.4;  bruce.WalkAmountMax  = 0.65;
        bruce.YOffset = -3; bruce.FlipXOffset = 0;

        jazz.AccelStart    = 3.9;  jazz.FullSpeedStart = 4.5;
        jazz.DecelStart    = 8.0;  jazz.WalkStop       = 8.75;
        jazz.WalkAmountMin = 0.35; jazz.WalkAmountMax  = 0.6;
        jazz.YOffset = -7; jazz.FlipXOffset = -9;

        // Stagger initial pause times
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;
        bruce.PauseEndTime = now + Random.Shared.NextDouble() * 2.0;
        jazz.PauseEndTime  = now + 8.0 + Random.Shared.NextDouble() * 6.0;
        bruce.PositionProgress = 0.3;
        jazz.PositionProgress  = 0.7;

        // Setup windows
        var bruceVideo = GetVideoPath("walk-bruce-01.webm");
        var jazzVideo  = GetVideoPath("walk-jazz-01.webm");
        bruce.Setup(bruceVideo);
        jazz.Setup(jazzVideo);

        bruce.Controller = this;
        jazz.Controller  = this;

        Characters.Add(bruce);
        Characters.Add(jazz);

        if (!_settings.HasCompletedOnboarding)
            TriggerOnboarding();

        // Start the 60fps CompositionTarget rendering loop
        _isRunning = true;
        CompositionTarget.Rendering += OnTick;
    }

    public void Stop()
    {
        _isRunning = false;
        CompositionTarget.Rendering -= OnTick;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (!_isRunning) return;
        var taskbar = TaskbarHelper.GetTaskbarInfo();
        var (dockX, dockWidth) = TaskbarHelper.GetWalkArea(taskbar);
        var characterBaseY = taskbar.AutoHide ? -1000 : // hide below screen if auto-hide active
            TaskbarHelper.GetCharacterBaseY(taskbar, Characters.FirstOrDefault()?.DisplayHeight ?? 200);

        if (taskbar.AutoHide)
        {
            foreach (var c in Characters) c.SetVisible(false);
            return;
        }

        // Stagger: if any character is walking, nudge paused ones to eventually walk too
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;
        var anyWalking = Characters.Any(c => c.IsWalking);
        foreach (var c in Characters)
        {
            if (c.IsPaused && !c.IsIdleForPopover && anyWalking && now >= c.PauseEndTime)
                c.PauseEndTime = now + Random.Shared.NextDouble() * 5.0 + 3.0;
        }

        foreach (var c in Characters)
        {
            c.SetVisible(true);
            c.Update(dockX, dockWidth, characterBaseY);
        }

        // Z-sort: smaller positionProgress = further left = lower z
        var sorted = Characters
            .Where(c => c.Window.IsVisible)
            .OrderBy(c => c.PositionProgress)
            .ToList();
        for (int i = 0; i < sorted.Count; i++)
        {
            // Topmost for the front character
            sorted[i].Window.Topmost = (i == sorted.Count - 1);
        }
    }

    private void TriggerOnboarding()
    {
        var bruce = Characters.FirstOrDefault(c => c.Name == "Bruce");
        if (bruce is null) return;
        bruce.IsOnboarding = true;
        Task.Delay(2000).ContinueWith(_ =>
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                bruce.CurrentPhrase = "hi!";
                bruce.ShowingCompletion = true;
                bruce.CompletionBubbleExpiry =
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0 + 600;
                bruce.ShowBubble("hi!", isCompletion: true);
                bruce.PlayCompletionSound();
            });
        });
    }

    public void CompleteOnboarding()
    {
        _settings.HasCompletedOnboarding = true;
        _settings.Save();
        foreach (var c in Characters) c.IsOnboarding = false;
    }

    private static string GetVideoPath(string filename)
    {
        var local = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", filename);
        if (System.IO.File.Exists(local)) return local;
        return local;
    }

    public void UpdateTheme()
    {
        _settings.Save();
        // Re-open popover windows inherit theme on next open
    }

    public void SetCharacterVisible(string name, bool visible)
    {
        var c = Characters.FirstOrDefault(x => x.Name == name);
        c?.SetVisible(visible);
    }

    public void UpdateCharacterSize(string name, Themes.CharacterSize size)
    {
        var c = Characters.FirstOrDefault(x => x.Name == name);
        if (c is null) return;
        c.Size = size;
        c.Window.Width  = c.DisplayWidth;
        c.Window.Height = c.DisplayHeight;
        if (name == "Bruce") { _settings.BruceSizeEnum = size; }
        else { _settings.JazzSizeEnum = size; }
        _settings.Save();
    }

    public void UpdateCharacterProvider(string name, AgentProviderKind provider)
    {
        var c = Characters.FirstOrDefault(x => x.Name == name);
        if (c is null) return;
        c.Provider = provider;
        if (name == "Bruce") { _settings.BruceProviderKind = provider; }
        else { _settings.JazzProviderKind = provider; }
        _settings.Save();
    }
}
