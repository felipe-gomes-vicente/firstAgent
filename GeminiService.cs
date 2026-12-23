using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace firstAgent;

public class GeminiService
{
    private readonly string _apiKey;
    private readonly HttpClient _httpClient;
    
    // Aqui definimos a instrução de sistema exigida para o projeto
    private const string SystemPrompt = @"You are a C# and .NET instructor at the balta plataform.
         Your feedback is technical, precise, didactic, and encouraging.
         ALWAYS respond in Brazilian Portuguese.";

    public GeminiService(string apiKey)
    {
        _apiKey = apiKey;
        _httpClient = new HttpClient();
    }

    public async Task<string> AnalisarCodigoAsync(string codigoCsharp)
    {
        // Utilizando o modelo gemini-1.5-flash, ideal para tarefas rápidas de texto e código
        string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={_apiKey}";
        // Montando a estrutura JSON (Payload) exatamente como a API do Google exige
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

        // Serializando o objeto anônimo para JSON
        string jsonPayload = JsonSerializer.Serialize(payload);
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        // Fazendo a requisição POST
        var response = await _httpClient.PostAsync(url, content);
        
        if (!response.IsSuccessStatusCode)
        {
            string erro = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erro na API do Gemini: {response.StatusCode} - {erro}");
        }

        var responseString = await response.Content.ReadAsStringAsync();

        // Extraindo a resposta do JSON dinamicamente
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