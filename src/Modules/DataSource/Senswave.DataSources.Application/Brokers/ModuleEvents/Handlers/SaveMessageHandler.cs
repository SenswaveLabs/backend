using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Events;
using Senswave.DataSources.Domain.Brokers.Repositories;

namespace Senswave.DataSources.Application.Brokers.Events.Handlers;

public class SaveMessageHandler(IServiceScopeFactory factory, ILogger<SaveMessageHandler> logger) : IModuleEventHandler<MessageNotification>
{
    public async Task Handle(MessageNotification notification, CancellationToken cancellationToken)
    {
        using var scope = factory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ISubscribtionRepository>();

        await repository.AddEventToSubscribtion(notification.SubscribtionId, notification.Payload);

        logger.LogInformation("Message saved for subscribtion {subscribtionId}", notification.SubscribtionId);
    }
}
