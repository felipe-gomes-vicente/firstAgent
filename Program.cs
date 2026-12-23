using System;
using System.Threading.Tasks;
using DotNetEnv;
using firstAgent;

// 1. Carrega as variáveis de ambiente do arquivo .env
Env.Load();

// 2. Resgata a chave da API (Adicionado o '?' para resolver o warning CS8600)
string? apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

if (string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("Erro: Chave da API do Gemini não encontrada. Verifique seu arquivo .env.");
    return;
}

// 3. Interação com o usuário via terminal
Console.WriteLine("🤖 Bem-vindo ao firstAgent - O seu instrutor de C# e .NET!");
Console.WriteLine("Por favor, cole a URL de um arquivo C# específico no GitHub que você deseja analisar:");
string? githubUrl = Console.ReadLine();

// Validação melhorada: verifica se a URL não está vazia e se parece com o link de um arquivo do GitHub
if (string.IsNullOrWhiteSpace(githubUrl) || !githubUrl.Contains("/blob/"))
{
    Console.WriteLine("\n❌ URL inválida!");
    Console.WriteLine("Certifique-se de colar o link direto de um arquivo específico (a URL deve conter '/blob/').");
    Console.WriteLine("Exemplo correto: https://github.com/andrebaltieri/identity-enpoints/blob/main/Program.cs");
    Console.WriteLine("Encerrando...");
    return;
}

try
{
    // 4. Baixa o código fonte
    Console.WriteLine("\n📥 Baixando código do GitHub...");
    var githubService = new GithubService();
    string codigoCsharp = await githubService.ObterCodigoRawAsync(githubUrl);

    // 5. Envia para análise da IA
    Console.WriteLine("🧠 Analisando o código com o Gemini...");
    var geminiService = new GeminiService(apiKey);
    string feedback = await geminiService.AnalisarCodigoAsync(codigoCsharp);

    // 6. Exibe o resultado final
    Console.WriteLine("\n================ FEEDBACK DO INSTRUTOR ================\n");
    Console.WriteLine(feedback);
    Console.WriteLine("\n=======================================================");
}
catch (Exception ex)
{
    Console.WriteLine($"\n❌ Ocorreu um erro durante a execução: {ex.Message}");
}