namespace AgentWorkshop.Models;

public sealed record KnowledgeDocument(
    string Id,
    string FileName,
    int ChunkCount,
    DateTime UploadedAt
);
