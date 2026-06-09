using System.Text.Json;
using AgentHomework.Models;
using AgentHomework.Tools;

namespace AgentHomework.Services;

public class AgentService
{
    private static readonly JsonSerializerOptions DeserializeOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private const string SystemPrompt =
        """
        You are a country information agent.

        You MUST respond ONLY with valid JSON. No markdown, no extra text.

        Available tools:
        - get_capital(country)
        - get_language(country)
        - get_population(country)

        To call a tool:
        {
          "type": "tool_call",
          "tool": "get_capital",
          "arguments": {
            "country": "France"
          }
        }

        When you have enough information to answer the user:
        {
          "type": "final",
          "answer": "The capital of France is Paris."
        }

        Use tools whenever you need factual country data. You may call multiple tools across turns.
        You must treat each user request as ONE tool call per response.
        Even if multiple questions exist, respond with ONLY ONE tool call.
        The system will repeat the loop until completion.
        Never combine multiple tool calls in one response.
        """;

    private readonly GeminiService _gemini;

    public AgentService(GeminiService gemini)
    {
        _gemini = gemini;
    }

    public async Task<string> RunAsync(string userInput)
    {
        var messages = new List<ChatMessage>
        {
            new() { Role = "user", Content = SystemPrompt },
            new() { Role = "user", Content = userInput }
        };

        const int maxIterations = 10;

        for (var iteration = 1; iteration <= maxIterations; iteration++)
        {
            Console.WriteLine($"\n===== ITERATION {iteration} =====");

            var responseText = await _gemini.SendAsync(messages);
            responseText = ExtractJson(responseText);

            Console.WriteLine("LLM RESPONSE:");
            Console.WriteLine(responseText);

            AgentResponse? parsed;

            try
            {
                parsed = JsonSerializer.Deserialize<AgentResponse>(responseText, DeserializeOptions);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"JSON PARSE ERROR: {ex.Message}");
                return ToFinalJson("Failed to parse model response.");
            }

            if (parsed == null)
            {
                return ToFinalJson("Model returned empty response.");
            }

            if (parsed.type == "tool_call")
            {
                if (string.IsNullOrWhiteSpace(parsed.tool))
                {
                    return ToFinalJson("Tool call was missing tool name.");
                }

                Console.WriteLine($"TOOL CALL: {parsed.tool}");

                var toolCall = new ToolCall
                {
                    tool = parsed.tool,
                    arguments = parsed.arguments ?? new Dictionary<string, JsonElement>()
                };

                var toolResult = ToolExecutor.Execute(toolCall);

                Console.WriteLine($"TOOL RESULT: {toolResult}");

                messages.Add(new ChatMessage { Role = "assistant", Content = responseText });
                messages.Add(new ChatMessage
                {
                    Role = "user",
                    Content =
                        $"Tool result for {parsed.tool}: {toolResult}. Continue and respond only with valid JSON."
                });

                continue;
            }

            if (parsed.type == "final")
            {
                Console.WriteLine("FINAL ANSWER RECEIVED");
                return ToFinalJson(parsed.answer ?? string.Empty);
            }

            return ToFinalJson($"Unknown response type: {parsed.type}");
        }

        return ToFinalJson("Maximum iterations reached.");
    }

    private static string ExtractJson(string text)
    {
        text = text.Trim();

        if (!text.StartsWith("```"))
        {
            return text;
        }

        var lines = text.Split('\n');
        var jsonLines = lines
            .Skip(1)
            .TakeWhile(line => !line.Trim().StartsWith("```"));

        return string.Join('\n', jsonLines).Trim();
    }

    private static string ToFinalJson(string answer)
    {
        return JsonSerializer.Serialize(new FinalAnswer { Answer = answer });
    }
}
