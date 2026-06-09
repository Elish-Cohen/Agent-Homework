using System.Text.Json;

namespace AgentHomework.Models;

public class AgentResponse
{
    public string type { get; set; } = string.Empty;

    public string? answer { get; set; }

    public string? tool { get; set; }

    public Dictionary<string, JsonElement>? arguments { get; set; }
}
