using AgentWorkshop.Models;

namespace AgentWorkshop.Services;

public sealed record ChunkMatch(
    string DocumentId,
    string FileName,
    string Text,
    double Score
);

/// <summary>
/// Abstraction over the searchable vector index. The in-memory implementation is
/// a placeholder that can later be replaced by a real vector database without
/// changing ingestion or chat code.
/// </summary>
public interface IVectorStore
{
    int Count { get; }

    void AddChunks(IEnumerable<DocumentChunk> chunks);

    void RemoveByDocument(string documentId);

    IReadOnlyList<ChunkMatch> Search(float[] queryEmbedding, int topK);
}
