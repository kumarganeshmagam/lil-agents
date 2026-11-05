namespace LilAgents.Core.Sessions;

public class CopilotSession : ProcessSession
{
    protected override string BinaryName => "copilot";
    protected override AgentProviderKind ProviderKind => AgentProviderKind.Copilot;
    protected override string[] FallbackPaths
    {
        get
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return [
                Path.Combine(home, "AppData", "Roaming", "npm", "copilot.cmd"),
                Path.Combine(home, ".npm-global", "bin", "copilot"),
            ];
        }
    }
    protected override string[] BuildArguments(string message) => ["suggest", "-t", "shell", message];
}
