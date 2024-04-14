using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Events;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Domain.Brokers.ValueObjects;

namespace Senswave.DataSources.Application.Brokers.Events.Handlers;

public class SaveMessageHandler(IServiceScopeFactory factory, ILogger<SaveMessageHandler> logger) : IModuleEventHandler<ProcessMessageNotification>
{
    public async Task Handle(ProcessMessageNotification notification, CancellationToken cancellationToken)
    {
        using var scope = factory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DataSourceContext>();

        var subscribtion = await context
                    .Subscribtions
                    .FirstOrDefaultAsync(s => s.ControlId == notification.ControlId, cancellationToken);

        if (subscribtion == null)
            return;

        var subscribtionEvent = new SubscribtionEvent
        {
            Payload = notification.Payload,
            ReceivedAtUtc = DateTime.UtcNow,
            Subscribtion = subscribtion
        };

        subscribtion.Events.Add(subscribtionEvent);

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Message saved for subscribtion {subscribtionId}", subscribtion.Id);
    }
}
