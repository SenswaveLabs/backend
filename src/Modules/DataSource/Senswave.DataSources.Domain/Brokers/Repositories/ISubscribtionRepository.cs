using MassTransit.Courier.Contracts;
using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Domain.Brokers.Repositories;

public interface ISubscribtionRepository
{
    Task<bool> AddEventToSubscribtion(Guid controlId, string payload);
    Task<Subscribtion?> GetSubscription(Guid subscriptionId, CancellationToken cancellationToken);

    Task<Subscribtion?> GetSubscriptionWithBroker(Guid subscriptionId, CancellationToken cancellationToken);
    
    Task AddSubscription(Subscribtion subscription, CancellationToken cancellationToken);

    Task<Subscribtion?> GetSubscriptionByTopic(Guid brokerId, string topic, CancellationToken cancellationToken);

}
