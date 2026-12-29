using MassTransit;
using Senswave.Abstractions.Messaging.Interfaces;

namespace Senswave.Infrastructure.Messaging.Implementations;

public sealed class PublishMessageBus(IPublishEndpoint publishEndpoint, ILogger<PublishMessageBus> logger) : IPublishMessageBus
{
    public async Task Publish<T>(T data, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            logger.LogInformation("[MessageType: {MessageType}] Publishing message.", typeof(T).Name);

            await publishEndpoint.Publish(data, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[MessageType: {MessageType}] Failed to publish message.", typeof(T).Name);
        }
    }
}
