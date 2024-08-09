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
            .Where(x => x.Broker.Id == brokerId)
            .OrderBy(x => x.CreatedAtUtc)
            .LastAsync(cancellationToken);

        session.Logs.Add(log);

        return await context.SaveChangesAsync(cancellationToken);
    }

    public Task<int> SessionFailedToStart(Session session, CancellationToken cancellationToken)
    {
        session.Finished = true;
        context.Sessions.Attach(session);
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

    public Task<List<Session>> GetBrokerSessions(Guid userId, Guid brokerId, int skip, int size, CancellationToken cancellationToken)
        => context.Sessions
        .Where(x => x.Broker.Id == brokerId)
        .Where(x => x.Broker.OwnerId == userId)
        .Skip(skip)
        .Take(size)
        .AsNoTracking()
        .OrderByDescending(x => x.CreatedAtUtc)
        .ToListAsync(cancellationToken);

    public Task<Session?> GetLatestSessionForBroker(Guid brokerId, Guid userId, CancellationToken cancellationToken)
         => context.Sessions
        .Where(x => x.Broker.Id == brokerId)
        .Where(x => x.Broker.OwnerId == userId)
        .AsNoTracking()
        .OrderBy(x => x.CreatedAtUtc)
        .LastOrDefaultAsync(cancellationToken);
}
