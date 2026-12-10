namespace AgentWorkshop.Services;

public interface ITextChunker
{
    /// <summary>
    /// Splits text into overlapping chunks suitable for embedding and retrieval.
    /// </summary>
    IReadOnlyList<string> Chunk(string text);
}
