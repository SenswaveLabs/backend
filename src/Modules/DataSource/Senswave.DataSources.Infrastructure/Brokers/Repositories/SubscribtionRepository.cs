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
}
