using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Repositories;

internal class SubscribtionRepository(DataSourcesContext context) : ISubscribtionRepository
{
    public Task<Subscribtion?> GetSubscription(Guid subscriptionId, CancellationToken cancellationToken)
        => context.Subscribtions
        .FirstOrDefaultAsync(x => x.Id == subscriptionId, cancellationToken);

    public Task<Subscribtion?> GetSubscriptionWithBroker(Guid subscriptionId, CancellationToken cancellationToken)
        => context.Subscribtions
            .Include(s => s.Broker)
            .FirstOrDefaultAsync(x => x.Id == subscriptionId, cancellationToken);



    public Task AddSubscription(Subscribtion subscription, CancellationToken cancellationToken)
    {
        context.Subscribtions.Add(subscription);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<Subscribtion?> GetSubscriptionByTopic(Guid brokerId, string topic, CancellationToken cancellationToken)
        => context.Subscribtions
            .Include(s => s.Broker)
            .Where(s => s.Broker.Id == brokerId)
            .Where(s => s.Topic == topic)
            .FirstOrDefaultAsync(cancellationToken);
}
