using Microsoft.EntityFrameworkCore;
using Senswave.DataFlow.Domain.Entities;
using Senswave.DataFlow.Domain.ValueObjects;

namespace Senswave.DataFlow.Domain.Repositories.Subscribtions;

internal class SubscribtionRepository(FlowDbContext context) : ISubscribtionRepository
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
            CreatedAtUtc = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> AddSubscribtion(Guid controlId, Guid brokerId)
    {
        await context.AddAsync(new Subscribtion
        {
            ControlId = controlId,
            BrokerId = brokerId
        });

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
