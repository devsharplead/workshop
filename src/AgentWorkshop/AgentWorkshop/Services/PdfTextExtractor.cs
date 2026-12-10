using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace AgentWorkshop.Services;

/// <summary>
/// Extracts text from PDF files using PdfPig (pure managed .NET, no native deps).
/// Uses layout-aware line ordering and Persian/RTL normalization so the result is
/// searchable logical-order text rather than reversed visual-order glyphs.
/// </summary>
public sealed class PdfTextExtractor : IPdfTextExtractor
{
    public string ExtractText(byte[] pdfBytes)
    {
        using var document = PdfDocument.Open(pdfBytes);

        var builder = new StringBuilder();

        foreach (var page in document.GetPages())
        {
            var text = ContentOrderTextExtractor.GetText(page);

            if (string.IsNullOrWhiteSpace(text))
                continue;

            builder.AppendLine(text);
        }

        return PersianTextNormalizer.Normalize(builder.ToString());
    }
}
