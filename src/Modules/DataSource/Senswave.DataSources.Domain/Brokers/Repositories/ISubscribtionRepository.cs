using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Domain.Brokers.Repositories;

public interface ISubscribtionRepository
{
    Task<bool> AddEventToSubscribtion(Guid controlId, string payload);
    Task<Subscribtion?> GetSubscription(Guid subscriptionId, CancellationToken cancellationToken);

}
