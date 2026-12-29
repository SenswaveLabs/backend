using MassTransit;
using Senswave.Abstractions.Messaging.Interfaces;

namespace Senswave.Infrastructure.Messaging.Implementations;

public class MessageBus(IBus bus, ILogger<MessageBus> logger) : IMessageBus
{
    public async Task Publish<T>(T data, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            logger.LogInformation("[MessageType: {MessageType}] Publishing message.", typeof(T).Name);

            await bus.Publish(data, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[MessageType: {MessageType}] Failed to publish message.", typeof(T).Name);
        }
    }
}
