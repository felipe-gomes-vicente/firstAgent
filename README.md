<div align="center">

# 🤖 firstAgent

**An AI-powered C# / .NET code review agent integrated with Google Gemini**

Review any C# file on GitHub directly from your terminal — and export a **professionally formatted `.docx` report** straight to your `Downloads` folder.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-14-239120?style=flat-square&logo=csharp&logoColor=white)
![Google Gemini](https://img.shields.io/badge/Google%20Gemini-API%20v1beta-4285F4?style=flat-square&logo=googlegemini&logoColor=white)
![OpenXML](https://img.shields.io/badge/DOCX-OpenXML%203.5.1-2B579A?style=flat-square)

**English** | [Português (BR)](README.pt-BR.md)

</div>

---

## 💡 What is `firstAgent`?

`firstAgent` is a console AI agent built with **C# / .NET 10** and the **Google Gemini API** that acts like a senior C#/.NET specialist reviewing code from GitHub repositories.

Instead of vague or abstract feedback, every review delivers a **clear, friendly, and actionable report** covering modern .NET practices, architecture, maintainability, security, scalability, and operational readiness — complete with **exact locations**, **before/after code examples**, and a **prioritized action plan**.

---

## ✨ Key Features

- **🔍 GitHub C# File Analysis** — Validates GitHub `/blob/` URLs using `Uri.TryCreate`, converts them to `raw.githubusercontent.com`, and downloads source code safely with a `User-Agent` header.
- **🧠 Google Gemini Integration** — Calls the `generateContent` REST endpoint passing the key securely in the `x-goog-api-key` header (never in the query string) with a configurable model (`GEMINI_MODEL` / `Gemini:Model`).
- **📋 Structured, Actionable Feedback** — Every response follows a practical format (always in Brazilian Portuguese):
  1. **Resumo geral** — Short, friendly overview of the code.
  2. **Pontos fortes** — Specific strengths already present.
  3. **O que melhorar** — Detailed breakdown for each issue (*Onde / O problema / Por que importa / O que fazer / Antes & Depois*).
  4. **Plano de ação** — Prioritized checklist (*Alta / Média / Baixa*).
- **📄 Professional `.docx` Export** — Generates a styled A4 Word report with a navy header banner, metadata table, formatted headings, inline code highlights, shaded code blocks, lists/checklists, and dynamic page numbering (`Página X de Y`), saved directly to `~/Downloads`.
- **💻 Interactive Menu & CLI Mode** — Use the menu with retry flow on invalid URLs (showing a valid example and exiting only when you pick `Sair`), or run one-shot analysis via `dotnet run -- <url>`.
- **🔐 Secure & Flexible Configuration** — Supports **.NET User Secrets** (highest priority), **`.env` files**, and **OS environment variables**.

---

## 🔄 How It Works

```mermaid
flowchart LR
    A["User (Terminal / CLI)"] --> B["Program.cs<br/>Menu & DI"]
    B --> C["GithubService<br/>Validate & Fetch .cs"]
    C --> D["raw.githubusercontent.com"]
    B --> E["GeminiService<br/>x-goog-api-key Header"]
    E --> F["Google Gemini API"]
    B --> G["DocxReportService<br/>OpenXML Styling"]
    G --> H["~/Downloads/*.docx"]
```

---

## 🛠️ Technologies & Tools

| Category | Technology / Package | Version | Purpose |
| :--- | :--- | :---: | :--- |
| **Runtime & Language** | **.NET / C#** | `net10.0` | Console application platform |
| **AI Provider** | **Google Gemini API** | `v1beta` | Code review LLM (e.g., `gemini-3.5-flash`) |
| **Document Export** | **DocumentFormat.OpenXml** | `3.5.1` | Native styled `.docx` report generation |
| **Environment** | **DotNetEnv** | `3.2.0` | Loads variables from `.env` |
| **Secrets** | **Microsoft.Extensions.Configuration.UserSecrets** | `11.0.1` | Local secret storage outside the repo |
| **DI & HTTP** | **Microsoft.Extensions.DependencyInjection** | `11.0.1` | Dependency Injection container |
| **HTTP Lifecycle** | **Microsoft.Extensions.Http** | `11.0.1` | Managed `HttpClient` via `IHttpClientFactory` |
| **Agent SDK** | **Microsoft.Agents.AI** | `1.29.0` | Installed for future Agent SDK evolution |
| **Agent SDK (OpenAI)** | **Microsoft.Agents.AI.OpenAI** | `1.29.0` | Installed for future OpenAI-compatible evolution |

---

## 📁 Project Structure

```text
firstAgent/
├── Program.cs              # Entry point, DI container, configuration, interactive menu & CLI mode
├── GithubService.cs        # URL validation, raw URL conversion, and GitHub HTTP client
├── GeminiService.cs        # Google Gemini API client (x-goog-api-key) and structured prompt
├── DocxReportService.cs    # Markdown-to-DOCX generator with visual layout and styling
├── firstAgent.csproj       # Target framework, UserSecretsId, and NuGet dependencies
├── firstAgent.sln          # .NET solution file
├── .env.example            # Template for environment variables (no real secrets)
├── README.md               # Documentation (English - primary)
└── README.pt-BR.md         # Documentation (Portuguese - BR)
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A **Google Gemini API key** — get one at [Google AI Studio](https://aistudio.google.com/)

### 1. Clone the repository

```bash
git clone https://github.com/felipe-gomes-vicente/firstAgent.git
cd firstAgent
```

### 2. Configure your API key and model

The app checks configuration in this priority order:

#### Option A — .NET User Secrets *(recommended)*
```bash
dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY"
dotnet user-secrets set "Gemini:Model" "gemini-3.5-flash"
```
*(Also accepts `GEMINI_API_KEY` and `GEMINI_MODEL` as secret keys.)*

#### Option B — `.env` file
```bash
cp .env.example .env
```
Edit `.env`:
```env
GEMINI_API_KEY=your_api_key_here
GEMINI_MODEL=gemini-3.5-flash
```

#### Option C — OS Environment Variables
Set `GEMINI_API_KEY` and `GEMINI_MODEL` in your shell or system environment.

> [!IMPORTANT]
> `.env` is excluded by `.gitignore`. **Never commit your real API key.**

### 3. Restore and build

```bash
dotnet restore
dotnet build
```

---

## 🎯 Usage

### Interactive Mode

```bash
dotnet run
```

You will see the main menu:

```text
================ MENU PRINCIPAL ================
1 - Informar URL do GitHub para análise
2 - Sair
================================================
```

1. Choose `1` and paste a direct GitHub URL pointing to a `.cs` file:
   ```text
   https://github.com/andrebaltieri/identity-enpoints/blob/main/Program.cs
   ```
2. If the URL is invalid, the app explains the reason, shows a valid example, and lets you **try again** or **return to the menu**.
3. After printing the review, choose whether to save the `.docx` report to your `Downloads` folder (`S/n`).
4. The app stays active until you explicitly select `2 - Sair`.

### CLI Mode (One-Shot)

```bash
dotnet run -- https://github.com/user/repo/blob/main/File.cs
```

Downloads the file, prints the full review, **automatically saves** the `.docx` report to `~/Downloads`, and exits with code `0` (success) or `1` (error).

---

## 📄 Generated `.docx` Report

Reports are saved in your `Downloads` folder using the naming pattern:

```text
revisao-<FileName>-<YYYYMMDD-HHmmss>.docx
```

Each document includes:
- Navy header banner (`#1B365D`) with steel-blue accent bar (`#2E6DA4`)
- Metadata table (*Arquivo*, *URL do GitHub*, *Modelo Gemini*, *Data da revisão*)
- Styled headings with `KeepNext`, bold/italic emphasis, inline code badges, shaded code blocks with left accent border, bullet/numbered/checklist items, and dividers
- Running footer with dynamic page numbers (`Página X de Y`)
