namespace LilAgents.Core;

public enum MessageRole
{
    User,
    Assistant,
    Error,
    ToolUse,
    ToolResult
}

public record AgentMessage(MessageRole Role, string Text);
