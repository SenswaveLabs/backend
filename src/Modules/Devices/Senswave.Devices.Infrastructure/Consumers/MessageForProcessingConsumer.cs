using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Services;
using Senswave.Integration.DataTransfer.MessageReceivedFromDevice;

namespace Senswave.Devices.Infrastructure.Consumers;

public class MessageForProcessingConsumer(
    IOperationActionService operationService,
    IActionService actionService,
    ILogger<MessageForProcessingConsumer> logger) : IConsumer<MessageReceivedFromDeviceEvent>
{
    public async Task Consume(ConsumeContext<MessageReceivedFromDeviceEvent> context)
    {
        logger.LogDebug("[SubscriptionId: {SubscriptionId}] Processing message from data source module.",
            context.Message.SubscribtionId);

        var result = await operationService.IncomingOperationActionProcessing(
            context.Message.SubscribtionId,
            context.Message.Payload,
            context.CancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[SubscriptionId: {SubscriptionId}] Processing message from data source module failed.",
                context.Message.SubscribtionId);
            return;
        }

        logger.LogInformation("[SubscriptionId: {SubscriptionId}] [OperationIds: {OperationIds}] Message from data source module processed successfully.",
            context.Message.SubscribtionId, string.Join(", ", result.Data));

        await actionService.IncomingActionProcessing(result.Data, context.CancellationToken);
    }
}
