using LilAgents.Core.Sessions;

namespace LilAgents.Core;

public enum AgentProviderKind
{
    Claude,
    Codex,
    Copilot,
    Gemini,
    OpenCode,
    OpenClaw
}

public enum TitleFormat { Uppercase, LowercaseTilde, Capitalized }

public static class AgentProvider
{
    private static readonly Dictionary<AgentProviderKind, bool> _availability = [];

    public static IReadOnlyDictionary<AgentProviderKind, bool> Availability => _availability;

    public static string DisplayName(AgentProviderKind kind) => kind switch
    {
        AgentProviderKind.Claude   => "Claude",
        AgentProviderKind.Codex    => "Codex",
        AgentProviderKind.Copilot  => "Copilot",
        AgentProviderKind.Gemini   => "Gemini",
        AgentProviderKind.OpenCode => "OpenCode",
        AgentProviderKind.OpenClaw => "OpenClaw",
        _ => kind.ToString()
    };

    public static string BinaryName(AgentProviderKind kind) => kind switch
    {
        AgentProviderKind.Claude   => "claude",
        AgentProviderKind.Codex    => "codex",
        AgentProviderKind.Copilot  => "copilot",
        AgentProviderKind.Gemini   => "gemini",
        AgentProviderKind.OpenCode => "opencode",
        AgentProviderKind.OpenClaw => "openclaw",
        _ => kind.ToString().ToLower()
    };

    public static string TitleString(AgentProviderKind kind, TitleFormat format) => format switch
    {
        TitleFormat.Uppercase     => DisplayName(kind).ToUpper(),
        TitleFormat.LowercaseTilde => DisplayName(kind).ToLower(),
        TitleFormat.Capitalized   => DisplayName(kind),
        _ => DisplayName(kind)
    };

    public static string InputPlaceholder(AgentProviderKind kind) =>
        $"Ask {DisplayName(kind)}...";

    public static string GetInstallInstructions(AgentProviderKind kind) => kind switch
    {
        AgentProviderKind.Claude =>
            "To install, open PowerShell and run:\n  winget install Anthropic.Claude\n\nOr download from https://claude.ai/download",
        AgentProviderKind.Codex =>
            "To install, run:\n  npm install -g @openai/codex",
        AgentProviderKind.Copilot =>
            "To install, run:\n  npm install -g @github/copilot-cli",
        AgentProviderKind.Gemini =>
            "To install, run:\n  npm install -g @google/gemini-cli\n\nThen authenticate:\n  gemini auth",
        AgentProviderKind.OpenCode =>
            "To install, run:\n  winget install opencode\n\nOr: curl -fsSL https://opencode.ai/install | bash",
        AgentProviderKind.OpenClaw =>
            "OpenClaw is a self-hosted AI gateway.\n\nInstall: npm install -g openclaw\nStart:   openclaw gateway run\n\nDocs: https://docs.openclaw.ai",
        _ => ""
    };

    public static bool IsAvailable(AgentProviderKind kind)
    {
        if (kind == AgentProviderKind.OpenClaw)
            return !string.IsNullOrEmpty(OpenClawConfig.Load().AuthToken);
        return _availability.TryGetValue(kind, out var v) && v;
    }

    public static AgentProviderKind FirstAvailable =>
        Enum.GetValues<AgentProviderKind>().FirstOrDefault(k => IsAvailable(k), AgentProviderKind.Claude);

    public static async Task DetectAvailableProvidersAsync()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        var tasks = Enum.GetValues<AgentProviderKind>()
            .Where(k => k != AgentProviderKind.OpenClaw)
            .Select(async kind =>
            {
                var name = BinaryName(kind);
                var fallbacks = GetFallbackPaths(kind, home);
                var path = await ShellEnvironment.FindBinaryAsync(name, fallbacks);
                _availability[kind] = path is not null;
            });

        await Task.WhenAll(tasks);
        _availability[AgentProviderKind.OpenClaw] =
            !string.IsNullOrEmpty(OpenClawConfig.Load().AuthToken);
    }

    private static string[] GetFallbackPaths(AgentProviderKind kind, string home) => kind switch
    {
        AgentProviderKind.Claude => [
            Path.Combine(home, ".local", "bin", "claude"),
            Path.Combine(home, ".claude", "local", "bin", "claude"),
            Path.Combine(home, "AppData", "Local", "Programs", "claude", "claude.exe"),
        ],
        AgentProviderKind.Codex => [
            Path.Combine(home, "AppData", "Roaming", "npm", "codex.cmd"),
        ],
        AgentProviderKind.Copilot => [
            Path.Combine(home, "AppData", "Roaming", "npm", "copilot.cmd"),
        ],
        AgentProviderKind.Gemini => [
            Path.Combine(home, "AppData", "Roaming", "npm", "gemini.cmd"),
            Path.Combine(home, ".npm-global", "bin", "gemini"),
        ],
        AgentProviderKind.OpenCode => [
            Path.Combine(home, ".local", "bin", "opencode"),
            Path.Combine(home, "AppData", "Local", "opencode", "opencode.exe"),
        ],
        _ => []
    };

    public static IAgentSession CreateSession(AgentProviderKind kind) => kind switch
    {
        AgentProviderKind.Claude   => new ClaudeSession(),
        AgentProviderKind.Codex    => new CodexSession(),
        AgentProviderKind.Copilot  => new CopilotSession(),
        AgentProviderKind.Gemini   => new GeminiSession(),
        AgentProviderKind.OpenCode => new OpenCodeSession(),
        AgentProviderKind.OpenClaw => new OpenClawSession(),
        _ => new ClaudeSession()
    };
}
