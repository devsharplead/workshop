namespace AgentWorkshop.Models;


public sealed record ChatResponse(
    string SessionId,
    string Reply
);