using Senswave.DataSources.Domain.Brokers.Brokers.Entities;

namespace Senswave.DataSources.Domain.Brokers.Brokers.Repositories;

public interface IBrokerQueryRepository
{
    Task<Broker?> GetBroker(Guid brokerId, CancellationToken cancellationToken);
}
