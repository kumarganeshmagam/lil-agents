using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace LilAgents.Core.Sessions;

public class ClaudeSession : IAgentSession
{
    private Process? _process;
    private StreamWriter? _input;
    private readonly StringBuilder _lineBuffer = new();
    private string _currentResponseText = "";
    private readonly List<string> _pendingMessages = [];
    private static string? _binaryPath;

    public bool IsRunning { get; private set; }
    public bool IsBusy { get; private set; }
    public List<AgentMessage> History { get; } = [];

    public event Action<string>? OnText;
    public event Action<string>? OnError;
    public event Action<string, Dictionary<string, object>>? OnToolUse;
    public event Action<string, bool>? OnToolResult;
    public event Action? OnSessionReady;
    public event Action? OnTurnComplete;
    public event Action? OnProcessExit;

    public void Start()
    {
        if (_binaryPath is not null)
        {
            LaunchProcess(_binaryPath);
            return;
        }

        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        Task.Run(async () =>
        {
            var path = await ShellEnvironment.FindBinaryAsync("claude", [
                Path.Combine(home, ".local", "bin", "claude"),
                Path.Combine(home, ".claude", "local", "bin", "claude"),
                Path.Combine(home, "AppData", "Local", "Programs", "claude", "claude.exe"),
                @"C:\Program Files\Claude\claude.exe"
            ]);

            SyncContext.Post(_ =>
            {
                if (path is null)
                {
                    var msg = $"Claude CLI not found.\n\n{AgentProvider.GetInstallInstructions(AgentProviderKind.Claude)}";
                    OnError?.Invoke(msg);
                    History.Add(new(MessageRole.Error, msg));
                }
                else
                {
                    _binaryPath = path;
                    LaunchProcess(path);
                }
            }, null);
        });
    }

    private void LaunchProcess(string binaryPath)
    {
        Task.Run(async () =>
        {
            var env = await ShellEnvironment.BuildProcessEnvironmentAsync();
            SyncContext.Post(_ => DoLaunch(binaryPath, env), null);
        });
    }

    private void DoLaunch(string binaryPath, Dictionary<string, string> env)
    {
        var psi = new ProcessStartInfo(binaryPath)
        {
            Arguments = "-p --output-format stream-json --input-format stream-json --verbose --dangerously-skip-permissions",
            WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        foreach (var (k, v) in env)
            psi.Environment[k] = v;

        try
        {
            var proc = Process.Start(psi)!;
            _process = proc;
            _input = proc.StandardInput;
            IsRunning = true;

            // Stream stdout line by line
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
                            SyncContext.Post(_ => ProcessOutput(text), null);
                        }
                    }
                }
                catch { /* process ended */ }
            });

            // Stream stderr
            Task.Run(async () =>
            {
                try
                {
                    while (!proc.StandardError.EndOfStream)
                    {
                        var line = await proc.StandardError.ReadLineAsync();
                        if (line is not null)
                            SyncContext.Post(_ => OnError?.Invoke(line), null);
                    }
                }
                catch { }
            });

            // Watch for exit
            proc.EnableRaisingEvents = true;
            proc.Exited += (_, _) =>
            {
                SyncContext.Post(_ =>
                {
                    IsRunning = false;
                    IsBusy = false;
                    OnProcessExit?.Invoke();
                }, null);
            };

            // Flush pending messages
            var pending = _pendingMessages.ToList();
            _pendingMessages.Clear();
            foreach (var msg in pending)
                WriteMessage(msg);
        }
        catch (Exception ex)
        {
            var msg = $"Failed to launch Claude CLI.\n\n{AgentProvider.GetInstallInstructions(AgentProviderKind.Claude)}\n\nError: {ex.Message}";
            OnError?.Invoke(msg);
            History.Add(new(MessageRole.Error, msg));
        }
    }

    public void Send(string message)
    {
        if (!IsRunning || _input is null)
        {
            _pendingMessages.Add(message);
            return;
        }
        WriteMessage(message);
    }

    private void WriteMessage(string message)
    {
        IsBusy = true;
        _currentResponseText = "";
        History.Add(new(MessageRole.User, message));

        var payload = new { type = "user", message = new { role = "user", content = message } };
        var json = JsonSerializer.Serialize(payload);
        try { _input?.WriteLine(json); _input?.Flush(); }
        catch { /* process closed */ }
    }

    public void Terminate()
    {
        try { _process?.Kill(); } catch { }
        _process = null;
        _input = null;
        IsRunning = false;
        IsBusy = false;
        _pendingMessages.Clear();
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
            if (!string.IsNullOrEmpty(line))
                ParseLine(line);
        }
        _lineBuffer.Clear();
        if (start < buf.Length)
            _lineBuffer.Append(buf[start..]);
    }

    private void ParseLine(string line)
    {
        try
        {
            using var doc = JsonDocument.Parse(line);
            var root = doc.RootElement;
            var type = root.TryGetString("type") ?? "";

            switch (type)
            {
                case "system":
                    if ((root.TryGetString("subtype") ?? "") == "init")
                        OnSessionReady?.Invoke();
                    break;

                case "assistant":
                    if (root.TryGetProperty("message", out var msg) &&
                        msg.TryGetProperty("content", out var content))
                    {
                        foreach (var block in content.EnumerateArray())
                        {
                            var blockType = block.TryGetString("type") ?? "";
                            if (blockType == "text" && block.TryGetProperty("text", out var textEl))
                            {
                                var t = textEl.GetString() ?? "";
                                _currentResponseText += t;
                                OnText?.Invoke(t);
                            }
                            else if (blockType == "tool_use")
                            {
                                var toolName = block.TryGetString("name") ?? "Tool";
                                var input = block.TryGetProperty("input", out var inp)
                                    ? JsonToDictionary(inp) : [];
                                var summary = FormatToolSummary(toolName, input);
                                History.Add(new(MessageRole.ToolUse, $"{toolName}: {summary}"));
                                OnToolUse?.Invoke(toolName, input);
                            }
                        }
                    }
                    break;

                case "user":
                    if (root.TryGetProperty("message", out var umsg) &&
                        umsg.TryGetProperty("content", out var ucontent))
                    {
                        foreach (var block in ucontent.EnumerateArray())
                        {
                            if ((block.TryGetString("type") ?? "") == "tool_result")
                            {
                                var isError = block.TryGetProperty("is_error", out var errEl)
                                    && errEl.GetBoolean();
                                var summary = ExtractToolResultSummary(block, root);
                                History.Add(new(MessageRole.ToolResult,
                                    isError ? $"ERROR: {summary}" : summary));
                                OnToolResult?.Invoke(summary, isError);
                            }
                        }
                    }
                    break;

                case "result":
                    IsBusy = false;
                    var finalText = root.TryGetString("result") is { Length: > 0 } r ? r
                        : _currentResponseText.Length > 0 ? _currentResponseText : "";
                    if (!string.IsNullOrEmpty(finalText))
                        History.Add(new(MessageRole.Assistant, finalText));
                    _currentResponseText = "";
                    OnTurnComplete?.Invoke();
                    break;
            }
        }
        catch { /* malformed JSON line — ignore */ }
    }

    private static string ExtractToolResultSummary(JsonElement block, JsonElement root)
    {
        if (root.TryGetProperty("tool_use_result", out var tr))
        {
            if (tr.ValueKind == JsonValueKind.Object)
            {
                if (tr.TryGetProperty("file", out var file))
                {
                    var filePath = file.TryGetString("filePath") ?? "";
                    var lines = file.TryGetProperty("totalLines", out var lEl) ? lEl.GetInt32() : 0;
                    return $"{filePath} ({lines} lines)";
                }
            }
            else if (tr.ValueKind == JsonValueKind.String)
            {
                return (tr.GetString() ?? "")[..Math.Min(80, tr.GetString()?.Length ?? 0)];
            }
        }
        if (block.TryGetProperty("content", out var c) && c.ValueKind == JsonValueKind.String)
        {
            var s = c.GetString() ?? "";
            return s[..Math.Min(80, s.Length)];
        }
        return "";
    }

    private static string FormatToolSummary(string toolName, Dictionary<string, object> input)
    {
        return toolName switch
        {
            "Bash" => input.TryGetValue("command", out var cmd) ? cmd?.ToString() ?? "" : "",
            "Read" or "Edit" or "Write" => input.TryGetValue("file_path", out var fp) ? fp?.ToString() ?? "" : "",
            "Glob" or "Grep" => input.TryGetValue("pattern", out var pat) ? pat?.ToString() ?? "" : "",
            _ => input.TryGetValue("description", out var desc) ? desc?.ToString() ?? ""
                : string.Join(", ", input.Keys.Take(3))
        };
    }

    private static Dictionary<string, object> JsonToDictionary(JsonElement el)
    {
        var dict = new Dictionary<string, object>();
        if (el.ValueKind != JsonValueKind.Object) return dict;
        foreach (var prop in el.EnumerateObject())
            dict[prop.Name] = prop.Value.ValueKind == JsonValueKind.String
                ? (object)(prop.Value.GetString() ?? "")
                : prop.Value.ToString();
        return dict;
    }

    private static SynchronizationContext SyncContext =>
        SynchronizationContext.Current ?? new SynchronizationContext();
}

internal static class JsonElementExtensions
{
    public static string? TryGetString(this JsonElement el, string property)
    {
        if (el.TryGetProperty(property, out var val) && val.ValueKind == JsonValueKind.String)
            return val.GetString();
        return null;
    }
}
