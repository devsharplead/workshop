
namespace OrderAgent.Api.Sessions;

public sealed class InMemorySessionStore
{
    private readonly ConcurrentDictionary<
        string,
        Lazy<Task<SessionEntry>>
    > _sessions = new();

    public async Task<(string SessionId, SessionEntry Entry)>
        GetOrCreateAsync(
            string? sessionId,
            AIAgent agent)
    {
        var id = string.IsNullOrWhiteSpace(sessionId)
            ? Guid.NewGuid().ToString("N")
            : sessionId;

        var lazy = _sessions.GetOrAdd(
            id,
            _ => new Lazy<Task<SessionEntry>>(
                async () =>
                {
                    var session = await agent.CreateSessionAsync();

                    return new SessionEntry(session);
                },
                LazyThreadSafetyMode.ExecutionAndPublication
            )
        );

        return (id, await lazy.Value);
    }

    public bool Remove(string sessionId)
    {
        return _sessions.TryRemove(sessionId, out _);
    }
}