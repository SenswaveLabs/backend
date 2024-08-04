using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Repositories;

namespace Senswave.DataSources.Infrastructure.Brokers.Repositories;

internal class SessionRepository(DataSourceContext context) : ISessionRepository
{
    public async Task<int> AddSessionLog(Guid sessionId, Log log, CancellationToken cancellationToken)
    {
        var session = await context.Sessions.FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);

        if (session == null)
            return 0;

        session.Logs.Add(log);

        return await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> CreateLogForCurrentBrokerSession(Guid brokerId, Log log, CancellationToken cancellationToken)
    {
        var session = await context.Sessions
            .Where(x => x.Connection.BrokerId == brokerId)
            .OrderBy(x => x.CreatedAtUtc)
            .LastAsync(cancellationToken);

        session.Logs.Add(log);

        return await context.SaveChangesAsync(cancellationToken);
    }

    public Task<int> SessionFailedToStart(Session session, CancellationToken cancellationToken)
    {
        context.Sessions.Attach(session);
        context.Connections.Attach(session.Connection);

        session.Finished = true;
        session.Connection.Status = ConnectionStatus.FailedToStart;
        //TODO: Verify if context saves changes
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<int> CreateSessionAndSave(Session session, CancellationToken cancellationToken)
    {
        context.Sessions.Add(session);
        return context.SaveChangesAsync(cancellationToken);
    }

    public async Task FinishSession(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await context.Sessions
            .FirstOrDefaultAsync(x => x.Id == sessionId, cancellationToken);

        if (session is null)
            return;

        session.Finished = true;

        session.Logs.Add(new Log 
        {
            Type = ClientEventType.FinishedByUser,

            Data = "{}",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        });

        await context.SaveChangesAsync(cancellationToken);
    }
}
