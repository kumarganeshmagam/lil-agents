namespace LilAgents.Core.Sessions;

public class GeminiSession : ProcessSession
{
    private bool _isFirstTurn = true;
    protected override string BinaryName => "gemini";
    protected override AgentProviderKind ProviderKind => AgentProviderKind.Gemini;
    protected override string[] FallbackPaths
    {
        get
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return [
                Path.Combine(home, ".local", "bin", "gemini"),
                Path.Combine(home, "AppData", "Roaming", "npm", "gemini.cmd"),
                Path.Combine(home, ".npm-global", "bin", "gemini"),
            ];
        }
    }

    protected override IEnumerable<string>? AdditionalPaths
    {
        get
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return [
                Path.Combine(home, ".npm-global", "bin"),
                Path.Combine(home, ".local", "bin"),
            ];
        }
    }

    protected override string[] BuildArguments(string message)
    {
        if (!_isFirstTurn)
        {
            _isFirstTurn = false;
            return ["--yolo", "--resume", "latest", "-p", message];
        }
        _isFirstTurn = false;
        return ["--yolo", "-p", message];
    }

    protected override bool IsProgressNoise(string line)
    {
        if (string.IsNullOrWhiteSpace(line)) return true;
        var t = line.TrimStart();
        if (t.StartsWith("✓") || t.StartsWith("→") || t.StartsWith("◆")) return true;
        if (line.Contains("Keychain initialization encountered an error")) return true;
        // Spinner characters
        return t.Length > 0 && "⠋⠙⠹⠸⠼⠴⠦⠧⠇⠏".Contains(t[0]);
    }
}
