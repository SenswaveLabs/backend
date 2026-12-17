using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Automations.Domain.Extensions;
using Senswave.Automations.Domain.Repositories;
using Senswave.Integration.Automations.Events;
using Senswave.Integration.Devices.Events;

namespace Senswave.Automations.Infrastructure.Consumers;

/// <summary>
/// Disables the automations that use deleted operations and asks their owners to review them.
/// Conditions and results are kept, so the user can see what was broken.
/// </summary>
internal sealed class OperationsDeletedConsumer(
    ICommandAutomationRepository commandRepository,
    IPublishMessageBus messageBus,
    ILogger<OperationsDeletedConsumer> logger) : IConsumer<OperationsDeletedEvent>
{
    public async Task Consume(ConsumeContext<OperationsDeletedEvent> context)
    {
        var deletedNames = context.Message.Operations
            .GroupBy(x => x.Id)
            .ToDictionary(x => x.Key, x => x.First().Name);

        if (deletedNames.Count == 0)
            return;

        var automations = await commandRepository.GetAutomationsUsingOperations(deletedNames.Keys, context.CancellationToken);

        if (automations.Count == 0)
            return;

        foreach (var automation in automations)
        {
            var names = automation.Conditions.Select(c => c.OperationId)
                .Concat(automation.Results.Select(r => r.OperationId))
                .Distinct()
                .Where(deletedNames.ContainsKey)
                .Select(id => deletedNames[id]);

            automation.MarkOperationsDeleted(names);
        }

        var updateResult = await commandRepository.UpdateAutomations([.. automations], context.CancellationToken);

        // The repository logs the cause. The broken operations are still shown, because operationMissing is computed on read.
        if (updateResult.IsFailure)
            return;

        logger.LogInformation("[Event: {eventId}] [Home: {homeId}] Disabled {count} automations that used deleted operations.",
            context.Message.EventId,
            context.Message.HomeId,
            automations.Count);

        foreach (var automation in automations)
        {
            await messageBus.Publish(new AutomationRequiresReviewEvent
            {
                AutomationId = automation.Id,
                HomeId = automation.HomesReference.HomeId,
                OwnerId = automation.HomesReference.OwnerId,
                ReviewType = automation.ReviewType.ToString()
            }, context.CancellationToken);
        }
    }
}
