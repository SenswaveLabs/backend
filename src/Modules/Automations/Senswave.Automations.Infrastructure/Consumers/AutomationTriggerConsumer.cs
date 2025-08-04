using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;

namespace Senswave.Automations.Infrastructure.Consumers;

public class AutomationTriggerConsumer(
    ILogger<AutomationTriggerConsumer> logger,
    IQueryAutomationRepository automationRepository,
    IAutomationActionService automationActionService
    ) : IConsumer<MessageOperationProcessedEvent>
{
    public async Task Consume(ConsumeContext<MessageOperationProcessedEvent> context)
    {
        var operationId = context.Message.OperationId;
        var homeId = context.Message.HomeId;
        
        logger.LogDebug("[Debug] Received MessageOperationProcessedEvent for operationId: {OperationId}, homeId: {HomeId}",
            operationId, homeId);
        
        var automationsToCheck = await
            automationRepository.GetAutomationsByHomeIdAndCondition(homeId, operationId, context.CancellationToken);

        await automationActionService.ProcessAutomationWithEvent(automationsToCheck, context.CancellationToken);

    }

}