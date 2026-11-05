namespace LilAgents.Core.Sessions;

public class CodexSession : ProcessSession
{
    protected override string BinaryName => "codex";
    protected override AgentProviderKind ProviderKind => AgentProviderKind.Codex;
    protected override string[] FallbackPaths
    {
        get
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return [
                Path.Combine(home, "AppData", "Roaming", "npm", "codex.cmd"),
                Path.Combine(home, ".npm-global", "bin", "codex"),
            ];
        }
    }
    protected override string[] BuildArguments(string message) => ["-q", message];
}
