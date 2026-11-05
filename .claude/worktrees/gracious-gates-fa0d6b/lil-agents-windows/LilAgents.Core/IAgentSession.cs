namespace LilAgents.Core;

public interface IAgentSession
{
    bool IsRunning { get; }
    bool IsBusy { get; }
    List<AgentMessage> History { get; }

    event Action<string>? OnText;
    event Action<string>? OnError;
    event Action<string, Dictionary<string, object>>? OnToolUse;
    event Action<string, bool>? OnToolResult;
    event Action? OnSessionReady;
    event Action? OnTurnComplete;
    event Action? OnProcessExit;

    void Start();
    void Send(string message);
    void Terminate();
}
