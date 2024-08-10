using Senswave.DataSources.Domain.Brokers.Brokers.Entities;

namespace Senswave.DataSources.Domain.Brokers.Brokers.Repositories;

public interface ISubscribtionRepository
{
    Task<Subscribtion?> GetSubscription(Guid subscriptionId, CancellationToken cancellationToken);

    Task<Subscribtion?> GetSubscriptionWithBroker(Guid subscriptionId, CancellationToken cancellationToken);

    Task AddSubscription(Subscribtion subscription, CancellationToken cancellationToken);

    Task<Subscribtion?> GetSubscriptionByTopic(Guid brokerId, string topic, CancellationToken cancellationToken);
}
