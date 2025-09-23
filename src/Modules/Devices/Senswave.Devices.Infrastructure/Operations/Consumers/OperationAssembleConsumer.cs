using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.Automations.TriggerOperationEvent;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class OperationAssembleConsumer(
    ILogger<OperationAssembleConsumer> logger,
    IOperationActionService operationActionService)
    : IConsumer<TriggerOperationByAutomationRequest>
{
    public async Task Consume(ConsumeContext<TriggerOperationByAutomationRequest> context)
    {
        var request = context.Message;

        foreach (var operationWithValue in request.OperationsWithValues)
        {
            logger.LogInformation("[Operation: {operation}] Assembling opration with automation.", operationWithValue.OperationId);

            await operationActionService.AssembleMessageAndSendToDeviceWithEvent(operationWithValue.OperationId,
                operationWithValue.Value, context.CancellationToken);
        }
    }

}