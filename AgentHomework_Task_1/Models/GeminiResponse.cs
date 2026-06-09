namespace AgentHomework.Models;

public class GeminiResponse
{
    public List<Candidate> candidates { get; set; } = new();
}

public class Candidate
{
    public Content content { get; set; } = new();
}

public class Content
{
    public List<Part> parts { get; set; } = new();
}

public class Part
{
    public string text { get; set; } = string.Empty;
}