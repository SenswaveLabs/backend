using MassTransit;
using Senswave.Integration.Devices.OperationAssemble;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class OperationAssembleConsumer(ILogger<OperationAssembleConsumer> logger) : IConsumer<OperationAssembleRequest>
{
    public async Task Consume(ConsumeContext<OperationAssembleRequest> context)
    {
        logger.LogError("[OperationId: {OperationId}] Received operation assemble request. But consumer disabled", context.Message.OperationId);

        await context.RespondAsync(new OperationAssembleResponse
        {
            StatusCode = InternalRequestStatus.Failure
        });

        //var operationSuccessfullySend = await operationService.AssembleMessageAndSendToDeviceWithEvent(
        //    context.Message.OperationId,
        //    context.Message.Value, 
        //    context.CancellationToken);

        //if (operationSuccessfullySend.IsFailure)
        //{
        //    await context.RespondAsync(new OperationAssembleResponse
        //    {
        //        StatusCode = InternalRequestStatus.Failure
        //    });

        //    return;
        //}

        //await deviceService.DeviceTileActionEvent([context.Message.OperationId], context.CancellationToken);
        //await widgetService.WidgetActionEvent([context.Message.OperationId], context.CancellationToken);

        //await context.RespondAsync(new OperationAssembleResponse
        //{
        //    StatusCode = InternalRequestStatus.Success
        //});
    }
}