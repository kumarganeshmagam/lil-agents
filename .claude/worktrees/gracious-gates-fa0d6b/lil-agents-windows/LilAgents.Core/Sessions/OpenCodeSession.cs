namespace LilAgents.Core.Sessions;

public class OpenCodeSession : ProcessSession
{
    protected override string BinaryName => "opencode";
    protected override AgentProviderKind ProviderKind => AgentProviderKind.OpenCode;
    protected override string[] FallbackPaths
    {
        get
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return [
                Path.Combine(home, ".local", "bin", "opencode"),
                Path.Combine(home, "AppData", "Local", "opencode", "opencode.exe"),
            ];
        }
    }
    protected override string[] BuildArguments(string message) => ["run", "-q", message];
}
