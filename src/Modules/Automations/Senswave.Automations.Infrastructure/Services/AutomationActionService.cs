using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Results;
using Senswave.Automations.Domain.Results.Types.Operation;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Automations.TriggerOperationEvent;

namespace Senswave.Automations.Infrastructure.Services;

internal sealed class AutomationActionService(
    ILogger<AutomationActionService> logger,
    IAutomationInterpreter automationInterpreter,
    ResultFactory resultFactory,
    IPublishMessageBus bus) : IAutomationActionService
{
    public async Task ProcessAutomationWithEvent(IList<Automation> automations, CancellationToken cancellationToken)
    {
        var automationsToTrigger = new List<Automation>();

        foreach (var automation in automations)
        {
            logger.LogInformation("[Autaomtion: {automation}] Processing automation.",
                automation.Id);

            if (!automation.IsEnabled)
            {
                logger.LogDebug("[Automation: {automation}] Automation is disabled, skipping.", automation.Id);
                continue;
            }

            if (await automationInterpreter.Interpret(automation, cancellationToken))
                automationsToTrigger.Add(automation);
        }

        var resultsToTrigger = automationsToTrigger
            .SelectMany(a => a.Results)
            .ToList();

        if (resultsToTrigger.Count == 0)
        {
            logger.LogDebug("No automation results to trigger.");
            return;
        }

        var operationsWithValues = new List<TriggerOperationWithValue>();
        foreach (var result in resultsToTrigger)
        {
            var created = resultFactory.Create(result);
            if (created.IsSuccess && created.Data is OperationResult { OperationId: { } operationId } operationResult)
            {
                operationsWithValues.Add(new TriggerOperationWithValue { OperationId = operationId, Value = operationResult.Value });
                continue;
            }

            logger.LogWarning("[AutomationResult: {resultId}] Skipping a result that cannot be created.", result.Id);
        }

        if (operationsWithValues.Count == 0)
            return;

        var eventMessage = new ExternalDeviceActionRequest { OperationsWithValues = operationsWithValues };

        await bus.Publish(eventMessage, cancellationToken);
    }
}
