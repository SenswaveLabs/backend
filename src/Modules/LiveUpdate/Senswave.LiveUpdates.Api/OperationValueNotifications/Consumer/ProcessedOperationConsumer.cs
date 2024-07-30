using MassTransit;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;
using Senswave.LiveUpdates.Api.Operations.Hub;

namespace Senswave.LiveUpdates.Api.Operations.Consumer;

public class ProcessedOperationConsumer(IHubContext<OperationvValueNotificationHub, 
    IOperationValueNotificationClient> hubContext,
    ILogger<OperationvValueNotificationHub> logger)
    : IConsumer<MessageOperationProcessedEvent>
{
    public async Task Consume(ConsumeContext<MessageOperationProcessedEvent> context)
    {
        var homeId = context.Message.HomeId;
        var operationId = context.Message.OperationId;

        try
        {
            logger.LogInformation("Sending update for home {homeId} with operation {operationId}", homeId, operationId);

            await hubContext.Clients
                .Group(homeId.ToString())
                .UpdateOperationValue(homeId, operationId, context.Message.OperationValue);
        }
        catch (Exception ex)
        {
            logger.LogDebug("Sending update failed for home {homeId} with {exception}", homeId, ex.Message);
            logger.LogInformation("Failed to transferupdate for home {homeId} with operation {operationId}", homeId, operationId);
        }
    }
}
