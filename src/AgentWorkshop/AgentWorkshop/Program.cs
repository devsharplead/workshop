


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

// Tools
builder.Services.AddSingleton<OrderTools>();

// Agent
builder.Services.AddSingleton<AIAgent>(sp =>
{
    var settings = sp.GetRequiredService<AISettings>();
    var tools = sp.GetRequiredService<OrderTools>();

    return OrderAgentFactory.Create(settings, tools);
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