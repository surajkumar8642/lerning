using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;
using System.Text.Json;

namespace AzureFunctionExamples;

public sealed class ChatFunction
{
    [Function("ChatFunction")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "chat")]
        HttpRequestData request)
    {
        var body = await JsonSerializer.DeserializeAsync<ChatRequest>(request.Body);
        var response = request.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(new
        {
            message = $"Function received: {body?.Prompt ?? "empty prompt"}"
        });
        return response;
    }

    private sealed record ChatRequest(string Prompt);
}
