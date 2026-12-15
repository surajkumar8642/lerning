using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AzureApiExamples;

public interface IAzureOpenAIService
{
    Task<string> GetResponseAsync(string prompt, CancellationToken cancellationToken);
}

public sealed class AzureOpenAIService(IConfiguration configuration, HttpClient httpClient)
    : IAzureOpenAIService
{
    public async Task<string> GetResponseAsync(
        string prompt,
        CancellationToken cancellationToken)
    {
        string endpoint = configuration["AZURE_OPENAI_ENDPOINT"]
            ?? throw new InvalidOperationException("Missing Azure OpenAI endpoint.");
        string apiKey = configuration["AZURE_OPENAI_API_KEY"]
            ?? throw new InvalidOperationException("Missing Azure OpenAI API key.");
        string deployment = configuration["AZURE_OPENAI_DEPLOYMENT"]
            ?? throw new InvalidOperationException("Missing Azure OpenAI deployment.");

        string url = $"{endpoint.TrimEnd('/')}/openai/deployments/" +
                     $"{deployment}/chat/completions?api-version=2024-10-21";

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Add("api-key", apiKey);
        request.Content = new StringContent(
            JsonSerializer.Serialize(new
            {
                messages = new[] { new { role = "user", content = prompt } },
                temperature = 0.2
            }),
            Encoding.UTF8,
            "application/json");

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}
