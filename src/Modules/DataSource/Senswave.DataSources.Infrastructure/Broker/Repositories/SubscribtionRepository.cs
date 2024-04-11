using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.ValueObjects;

namespace Senswave.DataSources.Infrastructure.Broker.Repositories;

internal class SubscribtionRepository(DataSourceContext context) : ISubscribtionRepository
{
    public async Task<bool> AddEventToSubscribtion(Guid controlId, string payload)
    {
        var subscribtion = await context.Subscribtions
            .FirstOrDefaultAsync(x => x.ControlId == controlId);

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

    public async Task<bool> AddSubscribtion(Guid controlId, Guid brokerId, string topic)
    {
        var item = new Subscribtion
        {
            ControlId = controlId,
            BrokerId = brokerId,
            Topic = topic
        };

        await context.AddAsync(item);

        var result = await context.SaveChangesAsync();

        return result > 0;
    }

    public async Task<bool> RemoveSubscribtion(Guid controlId)
    {
        var result = await context.Subscribtions
            .FirstOrDefaultAsync(x => x.ControlId == controlId);

        if (result is null)
            return false;

        context.Subscribtions.Remove(result);

        await context.SaveChangesAsync();

        return true;
    }
}
