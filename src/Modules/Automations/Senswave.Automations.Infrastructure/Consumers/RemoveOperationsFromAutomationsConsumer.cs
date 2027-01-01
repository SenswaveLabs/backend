using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Automations.Events;
using Senswave.Integration.Automations.RemoveOperations;
using Senswave.Integration.Shared;

namespace Senswave.Automations.Infrastructure.Consumers;

internal sealed class RemoveOperationsFromAutomationsConsumer(
    TimeProvider timeProvider,
    IAutomationOperationsService operationsService,
    IPublishMessageBus messageBus,
    ILogger<RemoveOperationsFromAutomationsConsumer> logger) : IConsumer<RemoveOperationsFromAutomationsRequest>
{
    public async Task Consume(ConsumeContext<RemoveOperationsFromAutomationsRequest> context)
    {
        try
        {
            var automations = await operationsService
                .RemoveOperations(context.Message.OperationIdToName, context.CancellationToken);

            foreach (var automation in automations)
            {
                await messageBus.Publish(new AutomationReviewRequiredEvent
                {
                    OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
                    HomeId = automation.HomesReference.HomeId,
                    AutomationId = automation.Id
                }, context.CancellationToken);
            }

            logger.LogInformation("[Count: {Count}] Removed deleted operations from automations.", automations.Count);

            await context.RespondAsync<RemoveOperationsFromAutomationsResponse>(BaseInternalResponse.Success());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Count: {Count}] Failed to remove operations from automations.", context.Message.OperationIdToName.Count);

            await context.RespondAsync<RemoveOperationsFromAutomationsResponse>(BaseInternalResponse.Failure(
                Error.ServerError("RemoveOperationsFromAutomationsFailed", "Failed to remove the operations from automations. Please try again.")));
        }
    }
}
