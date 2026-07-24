using System.ClientModel;
using HealthCare.Application.Abstraction.IServices;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;

public class GroqService : IGroqService
{
    private readonly ChatClient _chatClient;

    public GroqService(IConfiguration configuration)
    {
        var apiKey = configuration["Groq:ApiKey"];

        _chatClient = new ChatClient(
            model: "llama-3.3-70b-versatile",
            credential: new ApiKeyCredential(apiKey),
            options: new OpenAIClientOptions
            {
                Endpoint = new Uri("https://api.groq.com/openai/v1")
            });
    }


    public async Task<string> GetCompletionAsync(string prompt)
    {
        var messages = new List<ChatMessage>
        {
            new UserChatMessage(prompt)
        };

        ChatCompletion response = await _chatClient.CompleteChatAsync(messages);

        return response.Content[0].Text;
    }
}