using System.Text.RegularExpressions;

namespace AgentWorkshop.Services;

/// <summary>
/// Simple character-based chunker with overlap. Breaks on word boundaries where
/// possible so Persian words are not split mid-token. This is intentionally
/// lightweight and can later be replaced by a token/sentence aware chunker.
/// </summary>
public sealed class TextChunker : ITextChunker
{
    private const int MaxChunkChars = 1000;
    private const int OverlapChars = 200;

    public IReadOnlyList<string> Chunk(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [];

        var normalized = Regex.Replace(text, @"\s+", " ").Trim();

        if (normalized.Length == 0)
            return [];

        if (normalized.Length <= MaxChunkChars)
            return [normalized];

        var chunks = new List<string>();
        var start = 0;

        while (start < normalized.Length)
        {
            var length = Math.Min(MaxChunkChars, normalized.Length - start);
            var end = start + length;

            // Prefer to end the chunk on a word boundary.
            if (end < normalized.Length)
            {
                var boundary = normalized.LastIndexOf(' ', end - 1, length);
                if (boundary > start)
                    end = boundary;
            }

            var chunk = normalized[start..end].Trim();
            if (chunk.Length > 0)
                chunks.Add(chunk);

            if (end >= normalized.Length)
                break;

            start = Math.Max(end - OverlapChars, start + 1);
        }

        return chunks;
    }
}
