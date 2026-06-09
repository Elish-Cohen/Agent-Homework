using AgentHomework.Services;

var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Set GEMINI_API_KEY environment variable.");
    return;
}  
var gemini = new GeminiService(apiKey);
var agent = new AgentService(gemini);
while (true)
{
    Console.WriteLine();
    Console.Write("Question (or 'exit'): ");

    var question = Console.ReadLine();

    if (string.Equals(question, "exit", StringComparison.OrdinalIgnoreCase))
        break;

    if (string.IsNullOrWhiteSpace(question))
        continue;

    var result = await agent.RunAsync(question);

    Console.WriteLine();
    Console.WriteLine("FINAL RESULT:");
    Console.WriteLine(result);
}