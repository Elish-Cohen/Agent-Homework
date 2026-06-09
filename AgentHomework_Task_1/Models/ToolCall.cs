using System.Text.Json;

namespace AgentHomework.Models;

public class ToolCall
{
    public string tool { get; set; } = string.Empty;

    public Dictionary<string, JsonElement> arguments { get; set; } = new();
}
