namespace AgentWorkshop.Models;

public sealed record DocumentChunk(
    string Id,
    string DocumentId,
    string FileName,
    int Index,
    string Text,
    float[] Embedding
);
