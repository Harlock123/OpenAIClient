// See https://aka.ms/new-console-template for more information

public class Program
{
    /// <summary>"0.1.0", from the csproj's Version.</summary>
    public static string Version =>
        typeof(Program).Assembly.GetName().Version is { } v ? $"{v.Major}.{v.Minor}.{v.Build}" : "?";

    public static async Task<int> Main(string[] args)
    {
        // Lets a build check that a packed program starts, without needing an Ollama server.
        if (args is ["--version" or "-v"])
        {
            Console.WriteLine($"OpenAIClient {Version}");
            return 0;
        }

        var client = new OllamaClient();
        Console.WriteLine("Generating story...");
        var story = await client.GenerateStoryAsync();
        Console.WriteLine("\nGenerated Story:");
        Console.WriteLine(story);
        return 0;
    }
}
