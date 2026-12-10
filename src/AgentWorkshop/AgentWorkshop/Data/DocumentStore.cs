using AgentWorkshop.Models;

namespace AgentWorkshop.Data;

/// <summary>
/// Thread-safe in-memory registry of uploaded knowledge base documents.
/// Document content/vectors live in the vector store; this store only keeps
/// lightweight metadata so it can later be replaced by a persistent repository.
/// </summary>
public sealed class DocumentStore
{
    private readonly object _sync = new();

    private readonly List<KnowledgeDocument> _documents = [];

    public void Add(KnowledgeDocument document)
    {
        lock (_sync)
        {
            _documents.Add(document);
        }
    }

    public IReadOnlyList<KnowledgeDocument> GetDocuments()
    {
        lock (_sync)
        {
            return [.. _documents];
        }
    }

    public bool Remove(string id)
    {
        lock (_sync)
        {
            return _documents.RemoveAll(d => d.Id == id) > 0;
        }
    }
}
