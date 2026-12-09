

namespace OrderAgent.Api.Sessions;

public sealed class SessionEntry
{
    public AgentSession Session { get; }

    public SemaphoreSlim Gate { get; } = new(1, 1);

    public SessionEntry(AgentSession session)
    {
        Session = session;
    }
}