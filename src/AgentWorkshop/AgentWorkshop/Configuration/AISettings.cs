namespace AgentDemo.Configuration;

public class AISettings
{
    public string ApiKey { get; set; } = string.Empty;

    public string Endpoint { get; set; } = string.Empty;

    public string AudioModel { get; set; } = string.Empty;

    public string ChatModel { get; set; } = string.Empty;

    public string EmbeddingModel { get; set; } = "text-embedding-3-small";

    public string Instructions { get; set; } = string.Empty;
}