namespace AgentWorkshop.Services;

public interface IPdfTextExtractor
{
    /// <summary>
    /// Extracts the plain text from a PDF file. Throws when the PDF cannot be parsed.
    /// </summary>
    string ExtractText(byte[] pdfBytes);
}
