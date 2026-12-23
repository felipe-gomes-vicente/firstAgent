using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace firstAgent;

public class GithubService
{
    private readonly HttpClient _httpClient;

    public GithubService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

        if (!_httpClient.DefaultRequestHeaders.UserAgent.Any())
        {
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("firstAgent/1.0");
        }
    }

    public static bool TryValidateGithubFileUrl(string? url, out Uri? githubUri, out string? errorMessage)
    {
        githubUri = null;
        errorMessage = null;

        if (string.IsNullOrWhiteSpace(url))
        {
            errorMessage = "A URL não pode estar vazia.";
            return false;
        }

        if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var parsed) ||
            (parsed.Scheme != Uri.UriSchemeHttp && parsed.Scheme != Uri.UriSchemeHttps))
        {
            errorMessage = "A URL informada não é uma URL HTTP/HTTPS válida.";
            return false;
        }

        if (!parsed.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase))
        {
            errorMessage = "A URL deve pertencer ao domínio github.com.";
            return false;
        }

        // Esperado: /{owner}/{repo}/blob/{ref}/{caminho/do/arquivo.cs}
        var segments = parsed.Segments;
        if (segments.Length < 5 || !segments[3].Equals("blob/", StringComparison.OrdinalIgnoreCase))
        {
            errorMessage = "A URL deve apontar diretamente para um arquivo no GitHub (contendo '/blob/').";
            return false;
        }

        if (!parsed.AbsolutePath.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
        {
            errorMessage = "A URL deve apontar para um arquivo C# (.cs).";
            return false;
        }

        githubUri = parsed;
        return true;
    }

    public static Uri ConvertToRawUri(Uri githubBlobUri)
    {
        ArgumentNullException.ThrowIfNull(githubBlobUri);

        var segments = githubBlobUri.Segments;
        if (segments.Length < 5 || !segments[3].Equals("blob/", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("A URL informada não é uma URL '/blob/' válida do GitHub.", nameof(githubBlobUri));
        }

        // Reconstrói o caminho removendo apenas o segmento "/blob/"
        string rawPath = string.Concat(segments[0], segments[1], segments[2], string.Concat(segments.Skip(4)));

        var builder = new UriBuilder(Uri.UriSchemeHttps, "raw.githubusercontent.com")
        {
            Path = rawPath
        };

        return builder.Uri;
    }

    public async Task<string> ObterCodigoRawAsync(Uri githubUri, CancellationToken cancellationToken = default)
    {
        Uri rawUri = ConvertToRawUri(githubUri);

        try
        {
            return await _httpClient.GetStringAsync(rawUri, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Não foi possível baixar o código do GitHub ({rawUri}): {ex.Message}", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new Exception($"A requisição para o GitHub expirou ou foi cancelada ({rawUri}).", ex);
        }
    }
}
