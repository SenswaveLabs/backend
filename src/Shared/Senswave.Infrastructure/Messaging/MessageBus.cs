using MassTransit;
using Senswave.Abstractions.Messaging;

namespace Senswave.Infrastructure.Messaging;

public class MessageBus(IBus bus, ILogger<MessageBus> logger) : IMessageBus
{
    public async Task Publish<T>(T data, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            logger.LogInformation("Event Type: {@RequestName}, Time: {@DateTimeUtc}, Message reported to message bus.",
                typeof(T).Name,
            DateTime.UtcNow);

            await bus.Publish(data, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while publishing message");
        }
    }
}
