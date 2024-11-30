using MassTransit;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Integration.Devices.OperationAssemble;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class OperationAssembleConsumer(
    IOperationService operationService,
    IWidgetService widgetService,
    IDeviceService deviceService)
    : IConsumer<OperationAssembleRequest>
{
    public async Task Consume(ConsumeContext<OperationAssembleRequest> context)
    {
        var operationSuccessfullySend = await operationService.AssembleMessageAndSendToDeviceWithProcessedEvent(
            context.Message.OperationId,
            context.Message.Value, 
            context.CancellationToken);

        if (operationSuccessfullySend.IsFailure)
        {
            await context.RespondAsync(new OperationAssembleResponse
            {
                StatusCode = InternalRequestStatus.Failure
            });

            return;
        }

        await deviceService.OperationAction([context.Message.OperationId], context.CancellationToken);
        await widgetService.OperationAction([context.Message.OperationId], context.CancellationToken);

        await context.RespondAsync(new OperationAssembleResponse
        {
            StatusCode = InternalRequestStatus.Success
        });
    }
}