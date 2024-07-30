using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Domain.Brokers.Repositories;

public interface IConnectionRepository
{
    Task<Connection?> GetConnection(Guid brokerId, Guid userId, CancellationToken cancellationToken);
    Task<bool> HasConnectionAccess(Guid brokerId, Guid userId, CancellationToken cancellationToken);
}
