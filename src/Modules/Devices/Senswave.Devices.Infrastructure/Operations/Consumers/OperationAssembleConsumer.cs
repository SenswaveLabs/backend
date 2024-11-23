using MassTransit;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.Devices.OperationAssemble;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class OperationAssembleConsumer(
    IOperationService operationService)
    : IConsumer<OperationAssembleRequest>
{
    public async Task Consume(ConsumeContext<OperationAssembleRequest> context)
    {
        var operationSuccessfullySend =
            await operationService.AssembleMessageAndSendToDeviceWithProcessedEvent(context.Message.OperationId,
                context.Message.Value, context.CancellationToken);

        var response = new OperationAssembleResponse();

        response.StatusCode = operationSuccessfullySend.IsFailure 
            ? InternalRequestStatus.Failure 
            : InternalRequestStatus.Success;

        //TODO: If success send Widget event and device tile update event if applicable

        await context.RespondAsync(response);
    }
}