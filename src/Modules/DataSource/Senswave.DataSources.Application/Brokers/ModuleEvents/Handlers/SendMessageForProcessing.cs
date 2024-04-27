using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Events;
using Senswave.DataSources.Application.Brokers.Events.Handlers;
using Senswave.DataSources.Application.Brokers.Events;
using Senswave.Abstractions.Messaging;
using Senswave.Integration.DataSource.Events;

namespace Senswave.DataSources.Application.Brokers.ModuleEvents.Handlers;

internal class SendMessageForProcessing(IServiceScopeFactory factory, ILogger<SaveMessageHandler> logger) : IModuleEventHandler<MessageNotification>
{
    public async Task Handle(MessageNotification notification, CancellationToken cancellationToken)
    {
        using var scope = factory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IMessageBus>();

        var message = new MessageForProcessing
        {
            BrokerId = notification.BrokerId,
            SubscribtionId = notification.SubscribtionId,
            Payload = notification.Payload
        };

        await repository.Publish(message, cancellationToken);

        logger.LogInformation("Message for subscribtion: {subscribtion} send for processing", notification.SubscribtionId);
    }
}
