using System;
using System.Threading.Tasks;
using DotNetEnv;
using firstAgent;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// 1. Carrega variáveis do arquivo .env (opcional)
Env.Load();

// 2. Carrega User Secrets (prioridade sobre o .env quando configurados)
var configuration = new ConfigurationBuilder()
    .AddUserSecrets<Program>(optional: true)
    .Build();

string? apiKey = configuration["Gemini:ApiKey"]
    ?? configuration["GEMINI_API_KEY"]
    ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY");

string? model = configuration["Gemini:Model"]
    ?? configuration["GEMINI_MODEL"]
    ?? Environment.GetEnvironmentVariable("GEMINI_MODEL");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Erro: Chave da API do Gemini não encontrada.");
    Console.WriteLine("Configure GEMINI_API_KEY no arquivo .env ou via User Secrets:");
    Console.WriteLine("  dotnet user-secrets set \"Gemini:ApiKey\" \"SUA_CHAVE\"");
    return 1;
}

if (string.IsNullOrWhiteSpace(model))
{
    Console.WriteLine("Erro: Modelo do Gemini não encontrado.");
    Console.WriteLine("Configure GEMINI_MODEL no arquivo .env ou via User Secrets:");
    Console.WriteLine("  dotnet user-secrets set \"Gemini:Model\" \"gemini-3.5-flash\"");
    return 1;
}

// 3. Configura Injeção de Dependência e IHttpClientFactory
var services = new ServiceCollection();
services.AddHttpClient<GithubService>();
services.AddHttpClient(nameof(GeminiService));
services.AddTransient(sp =>
{
    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
    return new GeminiService(httpClientFactory.CreateClient(nameof(GeminiService)), apiKey, model);
});

using var serviceProvider = services.BuildServiceProvider();
var githubService = serviceProvider.GetRequiredService<GithubService>();
var geminiService = serviceProvider.GetRequiredService<GeminiService>();

Console.WriteLine("🤖 Bem-vindo ao firstAgent - O seu instrutor de C# e .NET!");

// 4. Modo CLI (argumento direto): dotnet run -- <url>
if (args.Length > 0)
{
    bool sucesso = await ExecutarAnaliseAsync(args[0], githubService, geminiService, model);
    return sucesso ? 0 : 1;
}

// 5. Modo interativo com menu (só encerra quando o usuário escolhe Sair)
while (true)
{
    Console.WriteLine("\n================ MENU PRINCIPAL ================");
    Console.WriteLine("1 - Informar URL do GitHub para análise");
    Console.WriteLine("2 - Sair");
    Console.WriteLine("================================================");
    Console.Write("Escolha uma opção: ");

    string? opcao = Console.ReadLine()?.Trim();

    if (opcao == "2")
    {
        Console.WriteLine("Encerrando. Bons estudos!");
        break;
    }

    if (opcao != "1")
    {
        Console.WriteLine("\n⚠️ Opção inválida! Digite 1 para informar uma URL ou 2 para sair.");
        continue;
    }

    await FluxoInserirUrlAsync(githubService, geminiService, model);
}

return 0;

static async Task FluxoInserirUrlAsync(
    GithubService githubService,
    GeminiService geminiService,
    string model)
{
    while (true)
    {
        Console.WriteLine("\nPor favor, cole a URL de um arquivo C# (.cs) específico no GitHub que você deseja analisar:");
        string? githubUrl = Console.ReadLine();

        if (GithubService.TryValidateGithubFileUrl(githubUrl, out Uri? githubUri, out string? errorMessage) &&
            githubUri is not null)
        {
            await ExecutarAnalisePorUriAsync(githubUri, githubService, geminiService, model);
            return;
        }

        Console.WriteLine($"\n❌ URL inválida: {errorMessage}");
        Console.WriteLine("Exemplo de URL válida esperada:");
        Console.WriteLine("  https://github.com/andrebaltieri/identity-enpoints/blob/main/Program.cs");

        while (true)
        {
            Console.WriteLine("\nO que deseja fazer?");
            Console.WriteLine("1 - Tentar inserir a URL novamente");
            Console.WriteLine("2 - Voltar ao menu principal");
            Console.Write("Escolha uma opção: ");

            string? escolha = Console.ReadLine()?.Trim();
            if (escolha == "1")
            {
                break;
            }

            if (escolha == "2")
            {
                return;
            }

            Console.WriteLine("\n⚠️ Opção inválida! Digite 1 ou 2.");
        }
    }
}

static async Task<bool> ExecutarAnaliseAsync(
    string? githubUrl,
    GithubService githubService,
    GeminiService geminiService,
    string model)
{
    if (!GithubService.TryValidateGithubFileUrl(githubUrl, out Uri? githubUri, out string? errorMessage) ||
        githubUri is null)
    {
        Console.WriteLine($"\n❌ URL inválida: {errorMessage}");
        Console.WriteLine("Exemplo de URL válida esperada:");
        Console.WriteLine("  https://github.com/andrebaltieri/identity-enpoints/blob/main/Program.cs");
        return false;
    }

    return await ExecutarAnalisePorUriAsync(githubUri, githubService, geminiService, model);
}

static async Task<bool> ExecutarAnalisePorUriAsync(
    Uri githubUri,
    GithubService githubService,
    GeminiService geminiService,
    string model)
{
    try
    {
        Console.WriteLine("\n📥 Baixando código do GitHub...");
        string codigoCsharp = await githubService.ObterCodigoRawAsync(githubUri);

        Console.WriteLine($"🧠 Analisando o código com o Gemini ({model})...");
        string feedback = await geminiService.AnalisarCodigoAsync(codigoCsharp);

        Console.WriteLine("\n================ FEEDBACK DO INSTRUTOR ================\n");
        Console.WriteLine(feedback);
        Console.WriteLine("\n=======================================================");
        return true;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n❌ Ocorreu um erro durante a execução: {ex.Message}");
        return false;
    }
}

// Necessário para AddUserSecrets<Program> com top-level statements
public partial class Program { }
