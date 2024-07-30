using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Domain.Brokers.Repositories;

public interface ISessionRepository
{
    Task<int> CreateSessionAndSave(Session session, CancellationToken cancellationToken);
    Task<int> SessionFailedToStart(Session session, CancellationToken cancellationToken);
}
