using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.Shared.Events;

namespace Senswave.DataFlow.Domain.Consumers;

public class BrokerConnectionCreatedConsumer(ILogger<BrokerConnectionCreatedConsumer> logger) : IConsumer<BrokerConnectionCreatedEvent>
{
    public async Task Consume(ConsumeContext<BrokerConnectionCreatedEvent> context)
    {
        var message = context.Message;
        logger.LogInformation("Broker connection created event received: {BrokerConnectionId}", message.Id);

        await Task.Delay(1000);
    }
}
