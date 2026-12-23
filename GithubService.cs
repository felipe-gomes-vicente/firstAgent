using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace firstAgent;

public class GithubService
{
    private readonly HttpClient _httpClient;

    public GithubService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<string> ObterCodigoRawAsync(string url)
    {
        // Converte a URL normal do GitHub para a versão Raw
        // Ex: https://github.com/usuario/repo/blob/main/Program.cs 
        // Vira: https://raw.githubusercontent.com/usuario/repo/main/Program.cs
        string urlRaw = url.Replace("github.com", "raw.githubusercontent.com").Replace("/blob/", "/");

        try
        {
            // Faz a requisição GET e retorna o texto puro (o código C#)
            return await _httpClient.GetStringAsync(urlRaw);
        }
        catch (Exception ex)
        {
            throw new Exception($"Não foi possível baixar o código do GitHub: {ex.Message}");
        }
    }
}