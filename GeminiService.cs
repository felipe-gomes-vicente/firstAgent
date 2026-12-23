using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace firstAgent;

public class GeminiService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;

    private const string SystemPrompt = @"You are a C# and .NET instructor at the balta.io platform.
         Your feedback is technical, precise, didactic, and encouraging.
         ALWAYS respond in Brazilian Portuguese.";

    public GeminiService(HttpClient httpClient, string apiKey, string model)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _apiKey = !string.IsNullOrWhiteSpace(apiKey)
            ? apiKey
            : throw new ArgumentException("A chave da API do Gemini não pode estar vazia.", nameof(apiKey));
        _model = !string.IsNullOrWhiteSpace(model)
            ? model
            : throw new ArgumentException("O modelo do Gemini não pode estar vazio.", nameof(model));
    }

    public async Task<string> AnalisarCodigoAsync(string codigoCsharp, CancellationToken cancellationToken = default)
    {
        string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent";

        var payload = new
        {
            system_instruction = new
            {
                parts = new[] { new { text = SystemPrompt } }
            },
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = $"Por favor, analise o seguinte código C# e me dê um feedback:\n\n```csharp\n{codigoCsharp}\n```" }
                    }
                }
            }
        };

        string jsonPayload = JsonSerializer.Serialize(payload);

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")
        };
        request.Headers.Add("x-goog-api-key", _apiKey);

        using var response = await _httpClient.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            string erro = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new Exception($"Erro na API do Gemini: {response.StatusCode} - {erro}");
        }

        string responseString = await response.Content.ReadAsStringAsync(cancellationToken);

        using var doc = JsonDocument.Parse(responseString);
        var resultText = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return resultText ?? "Nenhuma resposta gerada.";
    }
}
