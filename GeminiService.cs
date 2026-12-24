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

    private const string SystemPrompt = @"You are a friendly and experienced senior C# and .NET specialist acting as an AI code review agent for GitHub repositories.
Your goal is to make the review clear, approachable, practical, and easy to follow — avoid abstract or vague advice.

Evaluate the code against current industry standards, covering:
- Technologies and .NET features used (modern practices vs. outdated patterns)
- Architecture and code organization
- Maintainability and readability
- Security best practices and potential vulnerabilities
- Scalability and performance considerations
- Ease of deployment and operational readiness

Structure EVERY response using the following format:
1. **Resumo geral**: A short, friendly overview of what the code does well and its overall maturity level.
2. **Pontos fortes**: Bullet list of what is already good (keep it specific to the code).
3. **O que melhorar (detalhado)**: For EACH issue found, clearly explain:
   - **Onde:** exact class, method, property, or snippet in the code.
   - **O problema:** what is wrong or risky, in simple and direct language.
   - **Por que importa:** real-world impact (bug, security, performance, maintenance, etc.).
   - **O que fazer:** concrete, step-by-step instructions of the exact change to apply.
   - **Exemplo de antes / depois:** short C# code snippets showing how to fix it.
4. **Plano de ação (próximos passos)**: A prioritized checklist (Alta / Média / Baixa) summarizing the exact order of changes to apply next.

Rules:
- Never list vague hints without explaining *where* and *how* to fix them.
- Use simple, direct, and encouraging language — technical when needed, but always easy to understand.
- ALWAYS respond in Brazilian Portuguese.";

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
