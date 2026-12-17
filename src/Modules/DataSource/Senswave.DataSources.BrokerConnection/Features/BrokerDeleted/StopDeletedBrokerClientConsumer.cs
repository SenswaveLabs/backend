using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.Integration.DataSource.Events;

namespace Senswave.DataSources.BrokerConnection.Features.BrokerDeleted;

/// <summary>
/// Stops and disposes a client of a deleted broker. Such a client exists only when it was started
/// while the broker was being deleted; otherwise this does nothing.
/// </summary>
/// <remarks>
/// Not named DataSourceDeletedConsumer, because the queue name comes from the consumer name and
/// Homes already has a consumer with that name. The same queue would share the messages between them.
/// </remarks>
public class StopDeletedBrokerClientConsumer(
    IClientService clientService,
    ILogger<StopDeletedBrokerClientConsumer> logger) : IConsumer<DataSourceDeletedEvent>
{
    public async Task Consume(ConsumeContext<DataSourceDeletedEvent> context)
    {
        var brokerId = context.Message.BrokerId;
        var clientIds = clientService.GetClientIds();

        if (clientIds.IsFailure || !clientIds.Data.Contains(brokerId))
            return;

        var result = await clientService.StopClient(brokerId, context.CancellationToken);

        if (result.IsFailure)
        {
            logger.LogWarning("[Broker: {brokerId}] Failed to stop client of deleted broker.", brokerId);
            return;
        }

        logger.LogInformation("[Broker: {brokerId}] Client of deleted broker stopped.", brokerId);
    }
}
