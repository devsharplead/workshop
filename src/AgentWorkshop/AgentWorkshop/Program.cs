


var builder = WebApplication.CreateBuilder(args);

// Configuration
var aiSettings = builder.Configuration
    .GetSection("AI")
    .Get<AISettings>()
    ?? throw new InvalidOperationException(
        "AI configuration is missing."
    );

if (string.IsNullOrWhiteSpace(aiSettings.ApiKey))
    throw new InvalidOperationException("AI API Key is missing.");

builder.Services.AddSingleton(aiSettings);

// In-Memory Data
builder.Services.AddSingleton<InMemoryStore>();
builder.Services.AddSingleton<DocumentStore>();

// Document ingestion, embedding and retrieval services
builder.Services.AddSingleton<IPdfTextExtractor, PdfTextExtractor>();
builder.Services.AddSingleton<ITextChunker, TextChunker>();
builder.Services.AddSingleton<IEmbeddingService, EmbeddingService>();
builder.Services.AddSingleton<IVectorStore, InMemoryVectorStore>();
builder.Services.AddSingleton<IKnowledgeBaseRetriever, KnowledgeBaseRetriever>();

// Tools
builder.Services.AddSingleton<OrderTools>();
builder.Services.AddSingleton<DocumentTools>();

// Agent
builder.Services.AddSingleton<AIAgent>(sp =>
{
    var settings = sp.GetRequiredService<AISettings>();
    var tools = sp.GetRequiredService<OrderTools>();
    var documentTools = sp.GetRequiredService<DocumentTools>();

    return OrderAgentFactory.Create(settings, tools, documentTools);
});

// In-Memory Sessions
builder.Services.AddSingleton<InMemorySessionStore>();

var app = builder.Build();

// Home
app.MapGet("/", () => Results.Ok(new
{
    Application = "Customer Order Agent",
    Status = "Running"
}));

// Get all products
app.MapGet("/api/products", (InMemoryStore store) =>
{
    return Results.Ok(store.GetProducts());
});

// Get all demo orders
app.MapGet("/api/orders", (InMemoryStore store) =>
{
    return Results.Ok(store.GetOrders());
});

// List uploaded knowledge base documents
app.MapGet("/api/documents", (DocumentStore documents) =>
{
    return Results.Ok(documents.GetDocuments());
});

// Upload a PDF document into the knowledge base
app.MapPost("/api/documents/upload", async (
    IFormFile file,
    IPdfTextExtractor extractor,
    ITextChunker chunker,
    IEmbeddingService embeddings,
    IVectorStore vectorStore,
    DocumentStore documents,
    CancellationToken cancellationToken) =>
{
    if (file is null || file.Length == 0)
    {
        return Results.BadRequest(new
        {
            Error = "A non-empty PDF file is required."
        });
    }

    if (file.Length > 20 * 1024 * 1024)
    {
        return Results.BadRequest(new
        {
            Error = "The PDF exceeds the 20 MB limit."
        });
    }

    if (!file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
    {
        return Results.BadRequest(new
        {
            Error = "Only PDF files are supported."
        });
    }

    byte[] bytes;
    using (var memory = new MemoryStream())
    {
        await file.CopyToAsync(memory, cancellationToken);
        bytes = memory.ToArray();
    }

    string text;
    try
    {
        text = extractor.ExtractText(bytes);
    }
    catch (Exception exception)
    {
        return Results.BadRequest(new
        {
            Error = $"Could not read the PDF: {exception.Message}"
        });
    }

    var chunkTexts = chunker.Chunk(text);

    if (chunkTexts.Count == 0)
    {
        return Results.BadRequest(new
        {
            Error = "No text could be extracted from the PDF. " +
                    "It may be a scanned image or use unsupported fonts."
        });
    }

    IReadOnlyList<float[]> vectors;
    try
    {
        vectors = await embeddings.EmbedBatchAsync(
            chunkTexts,
            cancellationToken
        );
    }
    catch (Exception exception)
    {
        return Results.Problem(
            title: "Embedding generation failed.",
            detail: exception.Message,
            statusCode: StatusCodes.Status502BadGateway
        );
    }

    var documentId = Guid.NewGuid().ToString("N");
    var fileName = Path.GetFileName(file.FileName);

    var chunks = chunkTexts
        .Select((chunkText, index) => new DocumentChunk(
            $"{documentId}:{index}",
            documentId,
            fileName,
            index,
            chunkText,
            vectors[index]
        ))
        .ToList();

    vectorStore.AddChunks(chunks);

    var document = new KnowledgeDocument(
        documentId,
        fileName,
        chunks.Count,
        DateTime.UtcNow
    );

    documents.Add(document);

    return Results.Ok(document);
}).DisableAntiforgery();

// Delete a knowledge base document
app.MapDelete("/api/documents/{id}", (
    string id,
    DocumentStore documents,
    IVectorStore vectorStore) =>
{
    if (!documents.Remove(id))
        return Results.NotFound();

    vectorStore.RemoveByDocument(id);

    return Results.NoContent();
});

// Chat with Agent
app.MapPost("/api/chat", async (
    ChatRequest request,
    AIAgent agent,
    InMemorySessionStore sessions,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.BadRequest(new
        {
            Error = "Message is required."
        });
    }

    if (request.Message.Length > 4000)
    {
        return Results.BadRequest(new
        {
            Error = "Message is too long."
        });
    }

    var (sessionId, entry) = await sessions.GetOrCreateAsync(
        request.SessionId,
        agent
    );

    await entry.Gate.WaitAsync(cancellationToken);

    try
    {
        var response = await agent.RunAsync(
            request.Message,
            entry.Session,
            cancellationToken: cancellationToken
        );

        return Results.Ok(new AgentWorkshop.Models.ChatResponse(
            sessionId,
            response.Text
        ));
    }
    finally
    {
        entry.Gate.Release();
    }
});

// Delete conversation session
app.MapDelete("/api/sessions/{sessionId}", (
    string sessionId,
    InMemorySessionStore sessions) =>
{
    return sessions.Remove(sessionId)
        ? Results.NoContent()
        : Results.NotFound();
});

app.Run();