using Anthropic;
using Anthropic.Core;
using Anthropic.Models.Messages;

namespace DotNet_Claude_Streaming;

public class ClaudeStreamer
{
    private readonly string MODEL = "claude-sonnet-4-6";
    private readonly int MAX_TOKENS = 1024;
    private readonly AnthropicClient client;
    
    public ClaudeStreamer()
    {
        var apiKey = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");
        if (string.IsNullOrEmpty(apiKey))
        {
            throw new InvalidOperationException("ANTHROPIC_API_KEY environment variable is not set");
        }

        client = new AnthropicClient(new ClientOptions
        {
            ApiKey = apiKey
        });
    }
    
    public  async Task StreamClaudeResponse(string userInput)
    {
        Console.Write("Claude: ");
        MessageCreateParams parameters = new ()
        {
            Model = MODEL,
            MaxTokens = MAX_TOKENS,
            Messages =
            [
                new ()
                {
                    Role = "user",
                    Content = userInput
                }
         
            ]
        };
        var stream = client.Messages.CreateStreaming(parameters);
        await foreach (var streamEvent in stream)
        {
            if (!streamEvent.TryPickContentBlockDelta(out var delta))
                continue;

            switch (delta.Delta)
            {
                case { } d when d.TryPickText(out var textDelta):
                    Console.Write(textDelta.Text);
                    break;
            }
        }
    }
   
}