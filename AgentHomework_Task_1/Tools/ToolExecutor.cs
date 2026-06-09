using System.Text.Json;
using AgentHomework.Models;

namespace AgentHomework.Tools;

public static class ToolExecutor
{
    public static string Execute(ToolCall toolCall)
    {
        var country = GetArgument(toolCall.arguments, "country");

        if (string.IsNullOrWhiteSpace(country))
        {
            return "Missing country argument.";
        }

        return toolCall.tool switch
        {
            "get_capital" => CapitalTool.Execute(country),
            "get_language" => LanguageTool.Execute(country),
            "get_population" => PopulationTool.Execute(country),
            _ => $"Unknown tool: {toolCall.tool}"
        };
    }

    private static string GetArgument(Dictionary<string, JsonElement> arguments, string key)
    {
        if (!arguments.TryGetValue(key, out var value))
        {
            return string.Empty;
        }

        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString() ?? string.Empty,
            _ => value.ToString()
        };
    }
}
