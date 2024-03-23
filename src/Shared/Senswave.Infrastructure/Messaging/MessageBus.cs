using MassTransit;
using Senswave.Abstractions.Messaging;

namespace Senswave.Infrastructure.Messaging;

public sealed class MessageBus(IPublishEndpoint publishEndpoint, ILogger<MessageBus> logger) : IMessageBus
{
    public async Task Publish<T>(T data, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            logger.LogInformation("Event Type: {@RequestName}, Time: {@DateTimeUtc}, Message reported to message bus.", 
                typeof(T).Name,
                DateTime.UtcNow);

            await publishEndpoint.Publish(data, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while publishing message");
        }
    }
}