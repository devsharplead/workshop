using AgentWorkshop.Models;

namespace AgentWorkshop.Services;

/// <summary>
/// Lightweight in-memory vector store using cosine similarity. Suitable for a
/// small-to-medium knowledge base and deliberately avoids external infrastructure.
/// </summary>
public sealed class InMemoryVectorStore : IVectorStore
{
    private const double MinimumScore = 0.2;

    private readonly object _sync = new();

    private readonly List<DocumentChunk> _chunks = [];

    public int Count
    {
        get
        {
            lock (_sync)
            {
                return _chunks.Count;
            }
        }
    }

    public void AddChunks(IEnumerable<DocumentChunk> chunks)
    {
        lock (_sync)
        {
            _chunks.AddRange(chunks);
        }
    }

    public void RemoveByDocument(string documentId)
    {
        lock (_sync)
        {
            _chunks.RemoveAll(c => c.DocumentId == documentId);
        }
    }

    public IReadOnlyList<ChunkMatch> Search(float[] queryEmbedding, int topK)
    {
        if (topK <= 0)
            return [];

        lock (_sync)
        {
            return _chunks
                .Select(chunk => new
                {
                    Chunk = chunk,
                    Score = CosineSimilarity(queryEmbedding, chunk.Embedding)
                })
                .Where(x => x.Score >= MinimumScore)
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .Select(x => new ChunkMatch(
                    x.Chunk.DocumentId,
                    x.Chunk.FileName,
                    x.Chunk.Text,
                    x.Score
                ))
                .ToList();
        }
    }

    private static double CosineSimilarity(float[] a, float[] b)
    {
        if (a.Length != b.Length || a.Length == 0)
            return 0;

        double dot = 0;
        double magnitudeA = 0;
        double magnitudeB = 0;

        for (var i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            magnitudeA += a[i] * a[i];
            magnitudeB += b[i] * b[i];
        }

        if (magnitudeA == 0 || magnitudeB == 0)
            return 0;

        return dot / (Math.Sqrt(magnitudeA) * Math.Sqrt(magnitudeB));
    }
}
