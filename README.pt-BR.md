<div align="center">

# 🤖 firstAgent

**Agente de IA em C# / .NET para revisão de código integrado ao Google Gemini**

Revise qualquer arquivo C# do GitHub direto pelo terminal — e exporte um **relatório `.docx` profissional e formatado** direto na sua pasta `Downloads`.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-14-239120?style=flat-square&logo=csharp&logoColor=white)
![Google Gemini](https://img.shields.io/badge/Google%20Gemini-API%20v1beta-4285F4?style=flat-square&logo=googlegemini&logoColor=white)
![OpenXML](https://img.shields.io/badge/DOCX-OpenXML%203.5.1-2B579A?style=flat-square)

[English](README.md) | **Português (BR)**

</div>

---

## 💡 O que é o `firstAgent`?

O **firstAgent** é um agente de IA via console desenvolvido em **C# / .NET 10** e integrado à **API do Google Gemini**, atuando como um especialista sênior em C#/.NET para revisar código de repositórios no GitHub.

Em vez de sugestões vagas ou abstratas, cada revisão entrega um **feedback claro, amigável e acionável**, avaliando práticas modernas de .NET, arquitetura, manutenibilidade, segurança, escalabilidade e facilidade de implantação — com **localização exata**, **exemplos de antes/depois** e um **plano de ação priorizado**.

---

## ✨ Principais Funcionalidades

- **🔍 Análise de arquivos C# do GitHub** — Valida URLs `/blob/` com `Uri.TryCreate`, converte para `raw.githubusercontent.com` e baixa o código com o header `User-Agent`.
- **🧠 Integração com o Google Gemini** — Chama o endpoint REST `generateContent` enviando a chave no header `x-goog-api-key` (nunca na query string) e com modelo configurável (`GEMINI_MODEL` / `Gemini:Model`).
- **📋 Revisão estruturada e prática** — Toda resposta segue um formato objetivo (sempre em português do Brasil):
  1. **Resumo geral** — Visão rápida e amigável do código.
  2. **Pontos fortes** — O que já está bem feito.
  3. **O que melhorar** — Detalhamento de cada ponto (*Onde / O problema / Por que importa / O que fazer / Antes & Depois*).
  4. **Plano de ação** — Checklist priorizado (*Alta / Média / Baixa*).
- **📄 Exportação profissional em `.docx`** — Gera um documento Word em A4 com banner de cabeçalho, tabela de metadados, títulos estilizados, código inline destacado, blocos de código sombreados, listas/checklists e numeração dinâmica (`Página X de Y`), salvo em `~/Downloads`.
- **💻 Menu interativo e modo CLI** — Menu com opção de tentar inserir novamente uma URL inválida (com exemplo válido e saída apenas ao escolher `Sair`), além do modo direto `dotnet run -- <url>`.
- **🔐 Configuração segura e flexível** — Suporta **.NET User Secrets** (prioritário), arquivo **`.env`** e **variáveis de ambiente**.

---

## 🔄 Como Funciona

```mermaid
flowchart LR
    A["Usuário (Terminal / CLI)"] --> B["Program.cs<br/>Menu & DI"]
    B --> C["GithubService<br/>Valida & Baixa .cs"]
    C --> D["raw.githubusercontent.com"]
    B --> E["GeminiService<br/>Header x-goog-api-key"]
    E --> F["Google Gemini API"]
    B --> G["DocxReportService<br/>Design OpenXML"]
    G --> H["~/Downloads/*.docx"]
```

---

## 🛠️ Tecnologias e Ferramentas

| Categoria | Tecnologia / Pacote | Versão | Finalidade |
| :--- | :--- | :---: | :--- |
| **Plataforma** | **.NET / C#** | `net10.0` | Runtime e aplicação console |
| **IA** | **Google Gemini API** | `v1beta` | Modelo de revisão (ex.: `gemini-3.5-flash`) |
| **Exportação DOCX** | **DocumentFormat.OpenXml** | `3.5.1` | Geração nativa de relatórios `.docx` estilizados |
| **Variáveis de Ambiente** | **DotNetEnv** | `3.2.0` | Leitura de configurações do arquivo `.env` |
| **Segredos** | **Microsoft.Extensions.Configuration.UserSecrets** | `11.0.1` | Armazenamento local seguro fora do repositório |
| **DI** | **Microsoft.Extensions.DependencyInjection** | `11.0.1` | Container de Injeção de Dependência |
| **HTTP** | **Microsoft.Extensions.Http** | `11.0.1` | Gerenciamento de `HttpClient` via `IHttpClientFactory` |
| **Agent SDK** | **Microsoft.Agents.AI** | `1.29.0` | Instalado para evolução futura com SDK de agentes |
| **Agent SDK (OpenAI)** | **Microsoft.Agents.AI.OpenAI** | `1.29.0` | Instalado para evolução futura compatível com OpenAI |

---

## 📁 Estrutura do Projeto

```text
firstAgent/
├── Program.cs              # Ponto de entrada, DI, configuração, menu interativo e modo CLI
├── GithubService.cs        # Validação de URL, conversão para raw e cliente HTTP do GitHub
├── GeminiService.cs        # Cliente da API Google Gemini (x-goog-api-key) e prompt estruturado
├── DocxReportService.cs    # Gerador Markdown -> DOCX com layout visual profissional
├── firstAgent.csproj       # Framework alvo, UserSecretsId e dependências NuGet
├── firstAgent.sln          # Arquivo de solução .NET
├── .env.example            # Modelo de variáveis de ambiente (sem chaves reais)
├── README.md               # Documentação (Inglês - principal)
└── README.pt-BR.md         # Documentação (Português do Brasil)
```

---

## 🚀 Como Iniciar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Uma **chave da API do Google Gemini** — gere em [Google AI Studio](https://aistudio.google.com/)

### 1. Clone o repositório

```bash
git clone https://github.com/felipe-gomes-vicente/firstAgent.git
cd firstAgent
```

### 2. Configure sua chave de API e o modelo

A aplicação lê as configurações na seguinte ordem de prioridade:

#### Opção A — .NET User Secrets *(recomendado)*
```bash
dotnet user-secrets set "Gemini:ApiKey" "SUA_CHAVE_GEMINI"
dotnet user-secrets set "Gemini:Model" "gemini-3.5-flash"
```
*(Também aceita as chaves `GEMINI_API_KEY` e `GEMINI_MODEL`.)*

#### Opção B — Arquivo `.env`
```bash
cp .env.example .env
```
Edite o `.env`:
```env
GEMINI_API_KEY=sua_chave_aqui
GEMINI_MODEL=gemini-3.5-flash
```

#### Opção C — Variáveis de ambiente do sistema
Defina `GEMINI_API_KEY` e `GEMINI_MODEL` diretamente no terminal ou sistema operacional.

> [!IMPORTANT]
> O arquivo `.env` está ignorado no `.gitignore`. **Nunca faça commit de chaves reais.**

### 3. Restaure e compile

```bash
dotnet restore
dotnet build
```

---

## 🎯 Como Usar

### Modo Interativo

```bash
dotnet run
```

Será exibido o menu principal:

```text
================ MENU PRINCIPAL ================
1 - Informar URL do GitHub para análise
2 - Sair
================================================
```

1. Escolha `1` e cole a URL direta de um arquivo `.cs` no GitHub:
   ```text
   https://github.com/andrebaltieri/identity-enpoints/blob/main/Program.cs
   ```
2. Se a URL for inválida, o programa explica o motivo, exibe um exemplo válido e permite **tentar novamente** ou **voltar ao menu**.
3. Após exibir a revisão, escolha se deseja salvar o relatório `.docx` na pasta `Downloads` (`S/n`).
4. O programa continua em execução até você selecionar `2 - Sair`.

### Modo CLI (Execução Direta)

```bash
dotnet run -- https://github.com/usuario/repo/blob/main/Arquivo.cs
```

Baixa o arquivo, exibe a revisão completa, **salva automaticamente** o relatório `.docx` em `~/Downloads` e encerra com código `0` (sucesso) ou `1` (erro).

---

## 📄 Relatório `.docx` Gerado

Os arquivos são salvos na pasta `Downloads` com o padrão:

```text
revisao-<NomeDoArquivo>-<YYYYMMDD-HHmmss>.docx
```

Cada relatório inclui:
- Banner de cabeçalho azul-marinho (`#1B365D`) com faixa de destaque (`#2E6DA4`)
- Tabela de metadados (*Arquivo*, *URL do GitHub*, *Modelo Gemini*, *Data da revisão*)
- Títulos estilizados com `KeepNext`, negrito/itálico, código inline destacado, blocos de código sombreados com borda lateral azul, listas, checklists e divisórias
- Rodapé com numeração dinâmica de páginas (`Página X de Y`)
