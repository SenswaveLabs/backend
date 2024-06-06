using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.ValueObjects;

namespace Senswave.DataSources.Infrastructure.Brokers.Repositories;

internal class SubscribtionRepository(DataSourceContext context) : ISubscribtionRepository
{
    public async Task<bool> AddEventToSubscribtion(Guid SubscribtionId, string payload)
    {
        var subscribtion = await context.Subscribtions.FindAsync(SubscribtionId);

        if (subscribtion is null)
            return false;

        subscribtion.Events.Add(new SubscribtionEvent
        {
            Payload = payload,
            ReceivedAtUtc = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        return true;
    }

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
