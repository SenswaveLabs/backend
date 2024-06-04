using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Events;
using Senswave.Abstractions.Messaging;
using Senswave.Integration.Messaging.FromDevice;
using Senswave.DataSources.Application.Connection.ModuleEvents;

namespace Senswave.DataSources.Application.Connection.ModuleEvents.Handlers;

internal class SendMessageForProcessing(IServiceScopeFactory factory, ILogger<SaveMessageHandler> logger) : IModuleEventHandler<MessageNotification>
{
    public async Task Handle(MessageNotification notification, CancellationToken cancellationToken)
    {
        using var scope = factory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IMessageBus>();

        var message = new MessageReceivedFromDeviceEvent
        {
            BrokerId = notification.BrokerId,
            SubscribtionId = notification.SubscribtionId,
            Payload = notification.Payload
        };

        await repository.Publish(message, cancellationToken);

        logger.LogInformation("Message for subscribtion: {subscribtion} send for processing", notification.SubscribtionId);
    }
}
