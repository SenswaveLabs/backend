using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Domain.Brokers.Repositories;

public interface IEventConsumerRepository
{
    Task<Broker?> GetBrokerBySubscribtionId(Guid subscribtionId, CancellationToken cancellation = default);
}
