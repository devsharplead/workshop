namespace AgentWorkshop.Services;

public interface IKnowledgeBaseRetriever
{
    Task<IReadOnlyList<ChunkMatch>> RetrieveAsync(
        string query,
        int topK = 5,
        CancellationToken cancellationToken = default);
}
