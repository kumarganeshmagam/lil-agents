using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace LilAgents.Core.Sessions;

/// <summary>Base class for sessions that spawn a per-message process (Gemini, CodexSession, etc.)</summary>
public abstract class ProcessSession : IAgentSession
{
    private Process? _process;
    private readonly StringBuilder _lineBuffer = new();
    protected string CurrentResponseText = "";
    private bool _didReceiveJsonLine;

    public bool IsRunning { get; protected set; }
    public bool IsBusy { get; protected set; }
    public List<AgentMessage> History { get; } = [];

    public event Action<string>? OnText;
    public event Action<string>? OnError;
    public event Action<string, Dictionary<string, object>>? OnToolUse;
    public event Action<string, bool>? OnToolResult;
    public event Action? OnSessionReady;
    public event Action? OnTurnComplete;
    public event Action? OnProcessExit;

    protected abstract string BinaryName { get; }
    protected abstract string[] FallbackPaths { get; }
    protected abstract string[] BuildArguments(string message);
    protected abstract AgentProviderKind ProviderKind { get; }

    // Per-message process launch — override for persistent processes
    protected virtual bool IsPersistentProcess => false;

    public virtual void Start()
    {
        if (IsRunning) return;
        Task.Run(async () =>
        {
            var path = await ShellEnvironment.FindBinaryAsync(BinaryName, FallbackPaths);
            Post(() =>
            {
                if (path is null)
                {
                    var msg = $"{BinaryName} CLI not found.\n\n{AgentProvider.GetInstallInstructions(ProviderKind)}";
                    OnError?.Invoke(msg);
                    History.Add(new(MessageRole.Error, msg));
                }
                else
                {
                    BinaryPath = path;
                    IsRunning = true;
                    OnSessionReady?.Invoke();
                }
            });
        });
    }

    protected string? BinaryPath { get; private set; }

    public void Send(string message)
    {
        if (!IsRunning || BinaryPath is null) return;
        IsBusy = true;
        CurrentResponseText = "";
        _didReceiveJsonLine = false;
        _lineBuffer.Clear();
        History.Add(new(MessageRole.User, message));
        LaunchForMessage(BinaryPath, message);
    }

    private void LaunchForMessage(string binaryPath, string message)
    {
        Task.Run(async () =>
        {
            var env = await ShellEnvironment.BuildProcessEnvironmentAsync(AdditionalPaths);
            Post(() => DoLaunch(binaryPath, message, env));
        });
    }

    protected virtual IEnumerable<string>? AdditionalPaths => null;

    private void DoLaunch(string binaryPath, string message, Dictionary<string, string> env)
    {
        var psi = new ProcessStartInfo(binaryPath)
        {
            WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        var args = BuildArguments(message);
        foreach (var arg in args) psi.ArgumentList.Add(arg);
        foreach (var (k, v) in env) psi.Environment[k] = v;

        try
        {
            var proc = Process.Start(psi)!;
            _process = proc;
            var collected = new StringBuilder();

            Task.Run(async () =>
            {
                try
                {
                    while (!proc.StandardOutput.EndOfStream)
                    {
                        var chunk = new char[4096];
                        var read = await proc.StandardOutput.ReadAsync(chunk, 0, chunk.Length);
                        if (read > 0)
                        {
                            var text = new string(chunk, 0, read);
                            collected.Append(text);
                            Post(() => ProcessOutput(text));
                        }
                    }
                }
                catch { }
            });

            Task.Run(async () =>
            {
                try
                {
                    while (!proc.StandardError.EndOfStream)
                    {
                        var line = await proc.StandardError.ReadLineAsync();
                        if (line is not null && !IsProgressNoise(line))
                            Post(() => OnError?.Invoke(line));
                    }
                }
                catch { }
            });

            proc.EnableRaisingEvents = true;
            proc.Exited += (_, _) =>
            {
                Post(() =>
                {
                    // Flush any remaining buffer
                    if (_lineBuffer.Length > 0)
                    {
                        ParseLine(_lineBuffer.ToString());
                        _lineBuffer.Clear();
                    }
                    _process = null;
                    if (IsBusy)
                    {
                        if (!string.IsNullOrEmpty(CurrentResponseText) &&
                            (History.Count == 0 || History[^1].Role != MessageRole.Assistant))
                            History.Add(new(MessageRole.Assistant, CurrentResponseText));
                        IsBusy = false;
                        OnTurnComplete?.Invoke();
                    }
                });
            };
        }
        catch (Exception ex)
        {
            IsBusy = false;
            var msg = $"Failed to launch {BinaryName}: {ex.Message}";
            OnError?.Invoke(msg);
            History.Add(new(MessageRole.Error, msg));
        }
    }

    public void Terminate()
    {
        try { _process?.Kill(); } catch { }
        _process = null;
        IsRunning = false;
        IsBusy = false;
        _lineBuffer.Clear();
    }

    private void ProcessOutput(string text)
    {
        _lineBuffer.Append(text);
        var buf = _lineBuffer.ToString();
        var start = 0;
        int nl;
        while ((nl = buf.IndexOf('\n', start)) >= 0)
        {
            var line = buf[start..nl].TrimEnd('\r');
            start = nl + 1;
            if (!string.IsNullOrEmpty(line)) ParseLine(line);
        }
        _lineBuffer.Clear();
        if (start < buf.Length) _lineBuffer.Append(buf[start..]);
    }

    protected virtual void ParseLine(string line)
    {
        try
        {
            using var doc = JsonDocument.Parse(line);
            _didReceiveJsonLine = true;
            HandleJsonEvent(doc.RootElement);
            return;
        }
        catch { }

        // Plain text fallback
        if (!_didReceiveJsonLine)
        {
            CurrentResponseText += line + "\n";
            OnText?.Invoke(line + "\n");
        }
    }

    protected virtual void HandleJsonEvent(JsonElement root)
    {
        var type = root.TryGetString("type") ?? root.TryGetString("event") ?? "";
        switch (type)
        {
            case "content" or "text" or "delta" or "message":
                var t = root.TryGetString("text") ?? root.TryGetString("content") ?? "";
                if (!string.IsNullOrEmpty(t)) { CurrentResponseText += t; OnText?.Invoke(t); }
                break;
            case "tool_call" or "function_call" or "tool_use":
                var tn = root.TryGetString("name") ?? root.TryGetString("tool_name") ?? "Tool";
                if (tn == "activate_skill") return;
                OnToolUse?.Invoke(tn, []);
                History.Add(new(MessageRole.ToolUse, tn));
                break;
            case "done" or "end" or "complete" or "turn_end" or "result":
                if (IsBusy)
                {
                    IsBusy = false;
                    var result = root.TryGetString("result") ?? CurrentResponseText;
                    if (!string.IsNullOrEmpty(result))
                        History.Add(new(MessageRole.Assistant, result));
                    OnTurnComplete?.Invoke();
                }
                break;
            case "error":
                var err = root.TryGetString("message") ?? root.TryGetString("error") ?? "Unknown error";
                OnError?.Invoke(err);
                History.Add(new(MessageRole.Error, err));
                break;
        }
    }

    protected virtual bool IsProgressNoise(string line) => false;

    protected static void Post(Action action) =>
        (SynchronizationContext.Current ?? new SynchronizationContext()).Post(_ => action(), null);
}
