using OpenAI.Embeddings;

namespace AgentWorkshop.Services;

/// <summary>
/// Generates embeddings through the same OpenAI-compatible endpoint used by the
/// chat agent. The model is configured via <see cref="AISettings.EmbeddingModel"/>.
/// </summary>
public sealed class EmbeddingService : IEmbeddingService
{
    private const int BatchSize = 64;

    private readonly EmbeddingClient _client;

    public EmbeddingService(AISettings settings)
    {
        var options = new OpenAIClientOptions
        {
            Endpoint = new Uri(settings.Endpoint)
        };

        var client = new OpenAIClient(
            new System.ClientModel.ApiKeyCredential(settings.ApiKey),
            options
        );

        _client = client.GetEmbeddingClient(settings.EmbeddingModel);
    }

    public async Task<float[]> EmbedAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        var result = await _client.GenerateEmbeddingAsync(
            text,
            cancellationToken: cancellationToken
        );

        return result.Value.ToFloats().ToArray();
    }

    public async Task<IReadOnlyList<float[]>> EmbedBatchAsync(
        IReadOnlyList<string> texts,
        CancellationToken cancellationToken = default)
    {
        var vectors = new List<float[]>(texts.Count);

        for (var offset = 0; offset < texts.Count; offset += BatchSize)
        {
            var batch = texts
                .Skip(offset)
                .Take(BatchSize)
                .ToList();

            var result = await _client.GenerateEmbeddingsAsync(
                batch,
                cancellationToken: cancellationToken
            );

            foreach (var embedding in result.Value)
            {
                vectors.Add(embedding.ToFloats().ToArray());
            }
        }

        return vectors;
    }
}
