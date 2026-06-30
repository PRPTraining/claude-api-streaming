namespace DotNet_Claude_Streaming;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Claude Streamer - .NET Edition");
        Console.WriteLine(new string('-', 40));
        Console.WriteLine("Type your question (or 'quit' to exit):\n");

        try
        {
            var streamer = new ClaudeStreamer();

            while (true)
            {
                Console.Write("> ");
                var userInput = Console.ReadLine()?.Trim() ?? string.Empty;

                if (userInput.Equals("quit", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }

                if (string.IsNullOrWhiteSpace(userInput))
                {
                    Console.WriteLine("Please enter a valid question.\n");
                    continue;
                }

                await streamer.StreamClaudeResponse(userInput);
                Console.WriteLine("\n");
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.Error.WriteLine($"Configuration Error: {ex.Message}");
            Environment.Exit(1);
        }
        catch (HttpRequestException ex)
        {
            Console.Error.WriteLine($"API Error: {ex.Message}");
            Environment.Exit(1);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected Error: {ex.Message}");
            Environment.Exit(1);
        }
    }
}