using System.Net.Http;
using System.Text;
using System.Text.Json;
using AgentHomework.Models;

namespace AgentHomework.Services;

public class GeminiService
{
    private static readonly HttpClient HttpClient = new();
    private static readonly JsonSerializerOptions DeserializeOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly string _apiKey;

    public GeminiService(string apiKey)
    {
        _apiKey = apiKey;
    }

    public async Task<string> SendAsync(List<ChatMessage> messages)
    {
        var url =
            $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";

        var requestBody = new
        {
            contents = messages.Select(m => new
            {
                role = m.Role == "user" ? "user" : "model",
                parts = new[]
                {
                    new { text = m.Content }
                }
            })
        };

        var json = JsonSerializer.Serialize(requestBody);

        HttpResponseMessage response;

        try
        {
            response = await HttpClient.PostAsync(
                url,
                new StringContent(json, Encoding.UTF8, "application/json")
            );
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"NETWORK ERROR: {ex.Message}");
            return """{"type":"final","answer":"Network error contacting Gemini API."}""";
        }

        using (response)
        {
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("API ERROR:");
                Console.WriteLine(result);
                return $$"""{"type":"final","answer":"Gemini API error: {{response.StatusCode}}"}""";
            }

            var parsed = JsonSerializer.Deserialize<GeminiResponse>(result, DeserializeOptions);

            var text = parsed?.candidates?.FirstOrDefault()?.content?.parts?.FirstOrDefault()?.text;

            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("API RESPONSE (no text):");
                Console.WriteLine(result);
                return """{"type":"final","answer":"No response from model."}""";
            }

            return text;
        }
    }
}
