using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Domain.Brokers.Repositories;

public interface ISessionRepository
{
    Task<int> CreateSessionAndSave(Session session, CancellationToken cancellationToken);
    Task<int> SessionFailedToStart(Session session, CancellationToken cancellationToken);
    Task<int> AddSessionLog(Guid sessionId, Log log, CancellationToken cancellationToken);
    Task<int> CreateLogForCurrentBrokerSession(Guid id, Log log, CancellationToken cancellationToken);
    Task FinishSession(Guid sessionId, CancellationToken cancellationToken);
    Task<List<Session>> GetBrokerSessions(Guid userId, Guid brokerId, int skip, int size, CancellationToken cancellationToken);
    Task<Session?> GetLatestSessionForBroker(Guid brokerId, Guid userId, CancellationToken cancellationToken);
}
