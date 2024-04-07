using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.Shared.Events;

namespace Senswave.DataFlow.Domain.DataSourceClients.Consumers.DataSource;

public class BrokerConnectionCreatedConsumer(ILogger<BrokerConnectionCreatedConsumer> logger) : IConsumer<BrokerCreatedEvent>
{
    public async Task Consume(ConsumeContext<BrokerCreatedEvent> context)
    {
        var message = context.Message;
        logger.LogInformation("Broker connection created event received: {BrokerConnectionId}", message.Id);

        await Task.Delay(1000);
    }
}
