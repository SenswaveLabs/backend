using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;

namespace Senswave.DataSources.Infrastructure.Brokers.Repositories;

internal class SessionRepository(DataSourceContext context) : ISessionRepository
{
    public Task<int> CreateSessionAndSave(Session session, CancellationToken cancellationToken)
    {
        context.Sessions.Add(session);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<int> SessionFailedToStart(Session session, CancellationToken cancellationToken)
    {
        context.Sessions.Attach(session);
        context.Connections.Attach(session.Connection);

        session.Finished = true;
        session.Connection.Status = Domain.Brokers.Enums.ConnectionStatus.FailedToStart;
        //TODO: Verify if context saves changes
        return context.SaveChangesAsync(cancellationToken);
    }
}
