using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;

namespace Senswave.Automations.Infrastructure.Consumers;

public class AutomationTriggerConsumer(
    ILogger<AutomationTriggerConsumer> logger,
    IQueryAutomationRepository automationRepository,
    IAutomationActionService automationActionService
    ) : IConsumer<ProcessedOperationTriggerAutomationEvent>
{
    public async Task Consume(ConsumeContext<ProcessedOperationTriggerAutomationEvent> context)
    {
        var operationId = context.Message.OperationId;
        var homeId = context.Message.HomeId;

        logger.LogInformation("[OperationId: {OperationId}] [HomeId: {HomeId}] Starting processing of automations for home.",
            operationId, homeId);

        var automationIds = await automationRepository
            .GetAutomationIdsByHomeIdAndTrigger(homeId, operationId, context.CancellationToken);

        await automationActionService.ProcessAutomationWithEvent(
            automationIds, operationId, context.Message.Value, context.CancellationToken);
    }
}
