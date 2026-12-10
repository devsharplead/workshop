namespace AgentWorkshop.Services;

/// <summary>
/// Embeds the user query and performs semantic similarity search over the vector
/// store. Swapping in a different retrieval strategy (e.g. a vector database with
/// hybrid search) only requires a new <see cref="IVectorStore"/> implementation.
/// </summary>
public sealed class KnowledgeBaseRetriever : IKnowledgeBaseRetriever
{
    private readonly IEmbeddingService _embeddings;
    private readonly IVectorStore _vectorStore;

    public KnowledgeBaseRetriever(
        IEmbeddingService embeddings,
        IVectorStore vectorStore)
    {
        _embeddings = embeddings;
        _vectorStore = vectorStore;
    }

    public async Task<IReadOnlyList<ChunkMatch>> RetrieveAsync(
        string query,
        int topK = 5,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query) || _vectorStore.Count == 0)
            return [];

        var embedding = await _embeddings.EmbedAsync(
            PersianTextNormalizer.Normalize(query),
            cancellationToken
        );

        return _vectorStore.Search(embedding, topK);
    }
}
