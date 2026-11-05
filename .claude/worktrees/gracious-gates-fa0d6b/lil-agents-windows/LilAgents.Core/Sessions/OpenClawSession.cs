using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace LilAgents.Core.Sessions;

public class OpenClawConfig
{
    public string GatewayUrl { get; set; } = "http://localhost:3000";
    public string AuthToken { get; set; } = "";

    private static readonly string ConfigPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        ".openclaw", "config.json");

    public static OpenClawConfig Load()
    {
        try
        {
            if (File.Exists(ConfigPath))
            {
                var json = File.ReadAllText(ConfigPath);
                return JsonSerializer.Deserialize<OpenClawConfig>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                    ?? new();
            }
        }
        catch { }
        return new();
    }
}

public class OpenClawSession : IAgentSession
{
    private static readonly HttpClient _http = new();
    private readonly List<object> _conversationHistory = [];
    private bool _isCancelled;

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
        var config = OpenClawConfig.Load();
        if (string.IsNullOrEmpty(config.AuthToken))
        {
            var msg = AgentProvider.GetInstallInstructions(AgentProviderKind.OpenClaw);
            OnError?.Invoke(msg);
            History.Add(new(MessageRole.Error, msg));
            return;
        }
        IsRunning = true;
        OnSessionReady?.Invoke();
    }

    public void Send(string message)
    {
        if (!IsRunning) return;
        IsBusy = true;
        _isCancelled = false;
        History.Add(new(MessageRole.User, message));
        _conversationHistory.Add(new { role = "user", content = message });

        Task.Run(async () =>
        {
            try
            {
                var config = OpenClawConfig.Load();
                var request = new HttpRequestMessage(HttpMethod.Post,
                    $"{config.GatewayUrl.TrimEnd('/')}/v1/chat");
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", config.AuthToken);

                var body = JsonSerializer.Serialize(new
                {
                    messages = _conversationHistory,
                    stream = true
                });
                request.Content = new StringContent(body, Encoding.UTF8, "application/json");

                using var response = await _http.SendAsync(request,
                    HttpCompletionOption.ResponseHeadersRead);
                response.EnsureSuccessStatusCode();

                using var stream = await response.Content.ReadAsStreamAsync();
                using var reader = new StreamReader(stream);
                var sb = new StringBuilder();

                while (!reader.EndOfStream && !_isCancelled)
                {
                    var line = await reader.ReadLineAsync();
                    if (line is null) continue;
                    if (line.StartsWith("data: "))
                    {
                        var data = line[6..];
                        if (data == "[DONE]") break;
                        try
                        {
                            using var doc = JsonDocument.Parse(data);
                            var text = doc.RootElement
                                .GetProperty("choices")[0]
                                .GetProperty("delta")
                                .TryGetString("content") ?? "";
                            if (!string.IsNullOrEmpty(text))
                            {
                                sb.Append(text);
                                Post(() => OnText?.Invoke(text));
                            }
                        }
                        catch { }
                    }
                }

                var full = sb.ToString();
                if (!string.IsNullOrEmpty(full))
                    _conversationHistory.Add(new { role = "assistant", content = full });

                Post(() =>
                {
                    if (!string.IsNullOrEmpty(full))
                        History.Add(new(MessageRole.Assistant, full));
                    IsBusy = false;
                    OnTurnComplete?.Invoke();
                });
            }
            catch (Exception ex)
            {
                Post(() =>
                {
                    IsBusy = false;
                    OnError?.Invoke($"OpenClaw request failed: {ex.Message}");
                });
            }
        });
    }

    public void Terminate()
    {
        _isCancelled = true;
        IsRunning = false;
        IsBusy = false;
    }

    private static void Post(Action a) =>
        (SynchronizationContext.Current ?? new SynchronizationContext()).Post(_ => a(), null);
}
