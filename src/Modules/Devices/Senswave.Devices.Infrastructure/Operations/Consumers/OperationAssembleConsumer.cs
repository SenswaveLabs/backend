using MassTransit;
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
        logger.LogDebug("[Debug] Received trigger for operation assemble made by automations");
        
        var request = context.Message;
        
        foreach (var operationWithValue in request.OperationsWithValues)
        {
            logger.LogDebug("[Debug] Assembling operation with id: {OperationId} and value: {Value}",
                operationWithValue.OperationId, operationWithValue.Value);
            await operationActionService.AssembleMessageAndSendToDeviceWithEvent(operationWithValue.OperationId,
                operationWithValue.Value, context.CancellationToken);
        }
    }
    
}