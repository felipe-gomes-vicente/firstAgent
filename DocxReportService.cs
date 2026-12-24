using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace firstAgent;

public class DocxReportService
{
    private const string PrimaryColor = "1B365D";
    private const string AccentColor = "2E6DA4";
    private const string BodyTextColor = "1F2937";
    private const string MutedTextColor = "6B7280";
    private const string LightBgColor = "F8FAFC";
    private const string CodeBgColor = "F4F6F9";
    private const string InlineCodeBgColor = "F2F4F7";
    private const string InlineCodeTextColor = "B42318";
    private const string BorderColor = "D1D5DB";
    private const string SoftBorderColor = "E2E8F0";
    private const string DefaultFont = "Calibri";
    private const string CodeFont = "Consolas";

    private static readonly Regex InlineTokenRegex = new(
        @"(\*\*[^*]+\*\*|`[^`]+`|\*[^*]+\*)",
        RegexOptions.Compiled);

    private static readonly Regex NumberedListRegex = new(
        @"^(\s*)(\d+)\.\s+(.*)$",
        RegexOptions.Compiled);

    private static readonly Regex BulletListRegex = new(
        @"^(\s*)[-*•]\s+(.*)$",
        RegexOptions.Compiled);

    private static readonly Regex HeadingRegex = new(
        @"^(#{1,4})\s+(.*)$",
        RegexOptions.Compiled);

    public string GetDownloadsDirectory()
    {
        string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string downloads = Path.Combine(userProfile, "Downloads");

        if (!Directory.Exists(downloads))
        {
            Directory.CreateDirectory(downloads);
        }

        return downloads;
    }

    public string GerarRelatorio(Uri githubUri, string model, string markdownFeedback)
    {
        string downloadsDir = GetDownloadsDirectory();
        string rawFileName = Path.GetFileNameWithoutExtension(githubUri.AbsolutePath);
        string safeName = SanitizeFileName(string.IsNullOrWhiteSpace(rawFileName) ? "arquivo" : rawFileName);
        string timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        string outputPath = Path.Combine(downloadsDir, $"revisao-{safeName}-{timestamp}.docx");

        using (var document = WordprocessingDocument.Create(outputPath, WordprocessingDocumentType.Document))
        {
            var mainPart = document.AddMainDocumentPart();
            mainPart.Document = new Document(new Body());
            var body = mainPart.Document.Body!;

            // Rodapé institucional com numeração de páginas
            string footerRelId = AddFooter(mainPart);

            // Banner de cabeçalho
            body.AppendChild(CreateHeaderBanner(Path.GetFileName(githubUri.AbsolutePath)));
            body.AppendChild(CreateSpacer(160));

            // Tabela de metadados da análise
            body.AppendChild(CreateMetadataTable(githubUri, model, DateTime.Now));
            body.AppendChild(CreateSpacer(240));

            // Conteúdo convertido de Markdown para WordprocessingML
            AppendMarkdownContent(body, markdownFeedback);

            // Propriedades da página (A4 e margens equilibradas)
            body.AppendChild(CreateSectionProperties(footerRelId));

            mainPart.Document.Save();
        }

        return outputPath;
    }

    private static string AddFooter(MainDocumentPart mainPart)
    {
        var footerPart = mainPart.AddNewPart<FooterPart>();
        var paragraph = new Paragraph(
            new ParagraphProperties(
                new ParagraphBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4, Space = 6, Color = SoftBorderColor }),
                new SpacingBetweenLines { Before = "120", After = "0" },
                new Tabs(new TabStop { Val = TabStopValues.Right, Position = 9746 })),
            CreateStyledRun("firstAgent  •  Revisão técnica gerada com Google Gemini", 16, MutedTextColor),
            new Run(new TabChar()),
            CreateStyledRun("Página ", 16, MutedTextColor),
            new SimpleField(CreateStyledRun("1", 16, MutedTextColor)) { Instruction = " PAGE " },
            CreateStyledRun(" de ", 16, MutedTextColor),
            new SimpleField(CreateStyledRun("1", 16, MutedTextColor)) { Instruction = " NUMPAGES " });

        footerPart.Footer = new Footer(paragraph);
        footerPart.Footer.Save();

        return mainPart.GetIdOfPart(footerPart);
    }

    private static Table CreateHeaderBanner(string fileName)
    {
        var table = new Table(
            new TableProperties(
                new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct },
                new TableBorders(
                    new TopBorder { Val = BorderValues.None },
                    new BottomBorder { Val = BorderValues.Single, Size = 18, Space = 0, Color = AccentColor },
                    new LeftBorder { Val = BorderValues.None },
                    new RightBorder { Val = BorderValues.None },
                    new InsideHorizontalBorder { Val = BorderValues.None },
                    new InsideVerticalBorder { Val = BorderValues.None }),
                new TableCellMarginDefault(
                    new TopMargin { Width = "260", Type = TableWidthUnitValues.Dxa },
                    new BottomMargin { Width = "240", Type = TableWidthUnitValues.Dxa },
                    new LeftMargin { Width = "320", Type = TableWidthUnitValues.Dxa },
                    new RightMargin { Width = "320", Type = TableWidthUnitValues.Dxa })));

        var cell = new TableCell(
            new TableCellProperties(
                new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = PrimaryColor }),
            new Paragraph(
                new ParagraphProperties(new SpacingBetweenLines { Before = "0", After = "60" }),
                CreateStyledRun("REVISÃO TÉCNICA DE CÓDIGO", 34, "FFFFFF", bold: true)),
            new Paragraph(
                new ParagraphProperties(new SpacingBetweenLines { Before = "0", After = "0" }),
                CreateStyledRun($"Arquivo analisado: {fileName}  •  Agente C# / .NET", 20, "DCE7F3")));

        table.AppendChild(new TableRow(cell));
        return table;
    }

    private static Table CreateMetadataTable(Uri githubUri, string model, DateTime generatedAt)
    {
        var table = new Table(
            new TableProperties(
                new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct },
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = SoftBorderColor },
                    new BottomBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = SoftBorderColor },
                    new LeftBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = SoftBorderColor },
                    new RightBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = SoftBorderColor },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = SoftBorderColor },
                    new InsideVerticalBorder { Val = BorderValues.None }),
                new TableCellMarginDefault(
                    new TopMargin { Width = "90", Type = TableWidthUnitValues.Dxa },
                    new BottomMargin { Width = "90", Type = TableWidthUnitValues.Dxa },
                    new LeftMargin { Width = "180", Type = TableWidthUnitValues.Dxa },
                    new RightMargin { Width = "180", Type = TableWidthUnitValues.Dxa })));

        var rows = new (string Label, string Value)[]
        {
            ("Arquivo", Path.GetFileName(githubUri.AbsolutePath)),
            ("URL do GitHub", githubUri.ToString()),
            ("Modelo Gemini", model),
            ("Data da revisão", generatedAt.ToString("dd/MM/yyyy 'às' HH:mm"))
        };

        foreach (var (label, value) in rows)
        {
            var labelCell = new TableCell(
                new TableCellProperties(
                    new TableCellWidth { Width = "2400", Type = TableWidthUnitValues.Dxa },
                    new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = LightBgColor }),
                new Paragraph(
                    new ParagraphProperties(new SpacingBetweenLines { Before = "0", After = "0" }),
                    CreateStyledRun(label, 18, PrimaryColor, bold: true)));

            var valueCell = new TableCell(
                new TableCellProperties(
                    new TableCellWidth { Width = "7346", Type = TableWidthUnitValues.Dxa },
                    new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = "FFFFFF" }),
                new Paragraph(
                    new ParagraphProperties(new SpacingBetweenLines { Before = "0", After = "0" }),
                    CreateStyledRun(value, 18, BodyTextColor)));

            table.AppendChild(new TableRow(labelCell, valueCell));
        }

        return table;
    }

    private static void AppendMarkdownContent(Body body, string markdown)
    {
        var lines = markdown.Replace("\r\n", "\n").Split('\n');
        bool inCodeBlock = false;
        string codeLanguage = string.Empty;
        var codeLines = new List<string>();

        foreach (string rawLine in lines)
        {
            string trimmed = rawLine.Trim();

            if (trimmed.StartsWith("```"))
            {
                if (!inCodeBlock)
                {
                    inCodeBlock = true;
                    codeLanguage = trimmed[3..].Trim();
                    codeLines.Clear();
                }
                else
                {
                    body.AppendChild(CreateCodeBlock(codeLanguage, codeLines));
                    body.AppendChild(CreateSpacer(100));
                    inCodeBlock = false;
                    codeLanguage = string.Empty;
                    codeLines.Clear();
                }

                continue;
            }

            if (inCodeBlock)
            {
                codeLines.Add(rawLine);
                continue;
            }

            if (string.IsNullOrWhiteSpace(trimmed))
            {
                continue;
            }

            // Linha divisória Markdown (--- / ***)
            if (trimmed is "---" or "***" or "___")
            {
                body.AppendChild(CreateDivider());
                continue;
            }

            // Cabeçalhos (# a ####)
            var headingMatch = HeadingRegex.Match(trimmed);
            if (headingMatch.Success)
            {
                int level = headingMatch.Groups[1].Value.Length;
                string headingText = headingMatch.Groups[2].Value.Trim();
                body.AppendChild(CreateHeading(headingText, level));
                continue;
            }

            // Lista numerada
            var numberedMatch = NumberedListRegex.Match(rawLine);
            if (numberedMatch.Success)
            {
                int indentLevel = numberedMatch.Groups[1].Value.Length / 2;
                string number = numberedMatch.Groups[2].Value;
                string content = numberedMatch.Groups[3].Value;
                body.AppendChild(CreateListParagraph($"{number}.", content, indentLevel));
                continue;
            }

            // Lista com marcador (inclui checklist [ ] / [x])
            var bulletMatch = BulletListRegex.Match(rawLine);
            if (bulletMatch.Success)
            {
                int indentLevel = bulletMatch.Groups[1].Value.Length / 2;
                string content = bulletMatch.Groups[2].Value;
                string marker = "•";

                if (content.StartsWith("[ ] "))
                {
                    marker = "☐";
                    content = content[4..];
                }
                else if (content.StartsWith("[x] ", StringComparison.OrdinalIgnoreCase))
                {
                    marker = "☑";
                    content = content[4..];
                }

                body.AppendChild(CreateListParagraph(marker, content, indentLevel));
                continue;
            }

            // Parágrafo normal
            var paragraph = new Paragraph(
                new ParagraphProperties(
                    new SpacingBetweenLines { Before = "40", After = "110", Line = "276", LineRule = LineSpacingRuleValues.Auto }));
            AppendInlineFormattedRuns(paragraph, trimmed, 20, BodyTextColor);
            body.AppendChild(paragraph);
        }

        // Caso o bloco de código não tenha sido fechado
        if (inCodeBlock && codeLines.Count > 0)
        {
            body.AppendChild(CreateCodeBlock(codeLanguage, codeLines));
        }
    }

    private static Paragraph CreateHeading(string text, int level)
    {
        string cleanText = text.Replace("**", string.Empty);

        var (fontSize, color, spaceBefore, spaceAfter, withBottomBorder) = level switch
        {
            1 => (28, PrimaryColor, "280", "120", true),
            2 => (24, PrimaryColor, "240", "100", true),
            3 => (21, AccentColor, "180", "80", false),
            _ => (20, BodyTextColor, "140", "60", false)
        };

        var pPr = new ParagraphProperties(
            new KeepNext(),
            new SpacingBetweenLines { Before = spaceBefore, After = spaceAfter });

        if (withBottomBorder)
        {
            pPr.AppendChild(new ParagraphBorders(
                new BottomBorder { Val = BorderValues.Single, Size = 6, Space = 4, Color = AccentColor }));
        }

        return new Paragraph(pPr, CreateStyledRun(cleanText, fontSize, color, bold: true));
    }

    private static Paragraph CreateListParagraph(string marker, string content, int indentLevel)
    {
        int leftIndent = 420 + (indentLevel * 320);
        var pPr = new ParagraphProperties(
            new Indentation { Left = leftIndent.ToString(), Hanging = "240" },
            new SpacingBetweenLines { Before = "20", After = "70", Line = "264", LineRule = LineSpacingRuleValues.Auto });

        var paragraph = new Paragraph(pPr);
        paragraph.AppendChild(CreateStyledRun($"{marker} ", 20, AccentColor, bold: true));
        AppendInlineFormattedRuns(paragraph, content, 20, BodyTextColor);
        return paragraph;
    }

    private static Table CreateCodeBlock(string language, List<string> lines)
    {
        var table = new Table(
            new TableProperties(
                new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct },
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = SoftBorderColor },
                    new BottomBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = SoftBorderColor },
                    new LeftBorder { Val = BorderValues.Single, Size = 18, Space = 0, Color = AccentColor },
                    new RightBorder { Val = BorderValues.Single, Size = 4, Space = 0, Color = SoftBorderColor },
                    new InsideHorizontalBorder { Val = BorderValues.None },
                    new InsideVerticalBorder { Val = BorderValues.None }),
                new TableCellMarginDefault(
                    new TopMargin { Width = "110", Type = TableWidthUnitValues.Dxa },
                    new BottomMargin { Width = "110", Type = TableWidthUnitValues.Dxa },
                    new LeftMargin { Width = "180", Type = TableWidthUnitValues.Dxa },
                    new RightMargin { Width = "180", Type = TableWidthUnitValues.Dxa })));

        var cell = new TableCell(
            new TableCellProperties(
                new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = CodeBgColor }));

        if (!string.IsNullOrWhiteSpace(language))
        {
            cell.AppendChild(new Paragraph(
                new ParagraphProperties(new SpacingBetweenLines { Before = "0", After = "60" }),
                CreateStyledRun(language.ToUpperInvariant(), 15, MutedTextColor, bold: true)));
        }

        if (lines.Count == 0)
        {
            cell.AppendChild(new Paragraph(CreateCodeRun(string.Empty)));
        }
        else
        {
            foreach (string line in lines)
            {
                cell.AppendChild(new Paragraph(
                    new ParagraphProperties(
                        new SpacingBetweenLines { Before = "0", After = "20", Line = "220", LineRule = LineSpacingRuleValues.Auto }),
                    CreateCodeRun(line)));
            }
        }

        table.AppendChild(new TableRow(cell));
        return table;
    }

    private static Paragraph CreateDivider()
    {
        return new Paragraph(
            new ParagraphProperties(
                new SpacingBetweenLines { Before = "120", After = "120" },
                new ParagraphBorders(
                    new BottomBorder { Val = BorderValues.Single, Size = 4, Space = 1, Color = BorderColor })));
    }

    private static Paragraph CreateSpacer(int afterTwips)
    {
        return new Paragraph(
            new ParagraphProperties(
                new SpacingBetweenLines { Before = "0", After = afterTwips.ToString() }));
    }

    private static void AppendInlineFormattedRuns(Paragraph paragraph, string text, int fontSizeHalfPts, string color)
    {
        int lastIndex = 0;

        foreach (Match match in InlineTokenRegex.Matches(text))
        {
            if (match.Index > lastIndex)
            {
                paragraph.AppendChild(CreateStyledRun(text[lastIndex..match.Index], fontSizeHalfPts, color));
            }

            string token = match.Value;
            if (token.StartsWith("**") && token.EndsWith("**"))
            {
                paragraph.AppendChild(CreateStyledRun(token[2..^2], fontSizeHalfPts, color, bold: true));
            }
            else if (token.StartsWith('`') && token.EndsWith('`'))
            {
                paragraph.AppendChild(CreateInlineCodeRun(token[1..^1], fontSizeHalfPts - 2));
            }
            else if (token.StartsWith('*') && token.EndsWith('*'))
            {
                paragraph.AppendChild(CreateStyledRun(token[1..^1], fontSizeHalfPts, color, italic: true));
            }

            lastIndex = match.Index + match.Length;
        }

        if (lastIndex < text.Length)
        {
            paragraph.AppendChild(CreateStyledRun(text[lastIndex..], fontSizeHalfPts, color));
        }
    }

    private static Run CreateStyledRun(
        string text,
        int fontSizeHalfPts,
        string color,
        bool bold = false,
        bool italic = false)
    {
        var rPr = new RunProperties(
            new RunFonts { Ascii = DefaultFont, HighAnsi = DefaultFont, ComplexScript = DefaultFont },
            new FontSize { Val = fontSizeHalfPts.ToString() },
            new Color { Val = color });

        if (bold)
        {
            rPr.AppendChild(new Bold());
        }

        if (italic)
        {
            rPr.AppendChild(new Italic());
        }

        return new Run(rPr, new Text(text) { Space = SpaceProcessingModeValues.Preserve });
    }

    private static Run CreateInlineCodeRun(string text, int fontSizeHalfPts)
    {
        var rPr = new RunProperties(
            new RunFonts { Ascii = CodeFont, HighAnsi = CodeFont, ComplexScript = CodeFont },
            new FontSize { Val = fontSizeHalfPts.ToString() },
            new Color { Val = InlineCodeTextColor },
            new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = InlineCodeBgColor });

        return new Run(rPr, new Text($" {text} ") { Space = SpaceProcessingModeValues.Preserve });
    }

    private static Run CreateCodeRun(string text)
    {
        var rPr = new RunProperties(
            new RunFonts { Ascii = CodeFont, HighAnsi = CodeFont, ComplexScript = CodeFont },
            new FontSize { Val = "17" },
            new Color { Val = "0F172A" });

        return new Run(rPr, new Text(text) { Space = SpaceProcessingModeValues.Preserve });
    }

    private static SectionProperties CreateSectionProperties(string footerRelId)
    {
        return new SectionProperties(
            new FooterReference { Type = HeaderFooterValues.Default, Id = footerRelId },
            new PageSize { Width = 11906, Height = 16838 }, // A4
            new PageMargin
            {
                Top = 960,
                Right = 1080,
                Bottom = 960,
                Left = 1080,
                Header = 480,
                Footer = 480
            });
    }

    private static string SanitizeFileName(string name)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        string cleaned = new string(name.Select(ch => invalidChars.Contains(ch) ? '_' : ch).ToArray());
        return cleaned.Trim();
    }
}
