using Senswave.DataSources.Domain.Brokers.Sessions.Entities;

namespace Senswave.DataSources.Domain.Brokers.Sessions.Repositories;

public interface ISessionRepository
{
    Task<int> CreateSessionAndSave(Session session, CancellationToken cancellationToken);
    Task<int> SessionFailedToStart(Session session, CancellationToken cancellationToken);
    Task<int> AddSessionLog(Guid sessionId, Log log, CancellationToken cancellationToken);
    Task<int> CreateLogForCurrentBrokerSession(Guid id, Log log, CancellationToken cancellationToken);
    Task FinishSession(Guid sessionId, CancellationToken cancellationToken);
    Task<List<Session>> GetBrokerSessions(Guid userId, Guid brokerId, int skip, int size, CancellationToken cancellationToken);
    Task<Session?> GetLatestSessionForBroker(Guid brokerId, Guid userId, CancellationToken cancellationToken);
    Task<Session?> GetBrokerSessionWithLogs(Guid brokerId, Guid sessionId, Guid userId, CancellationToken cancellationToken);
}
