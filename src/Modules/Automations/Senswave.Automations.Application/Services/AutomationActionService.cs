using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Automations.TriggerOperationEvent;
using System.Text.Json.Nodes;

namespace Senswave.Automations.Application.Services;

public class AutomationActionService(
    ILogger<AutomationActionService> logger,
    IAutomationInterpreter automationInterpreter,
    // IRequestClient<TriggerOperationByAutomationRequest> triggerOperationClient
    IPublishMessageBus bus
) : IAutomationActionService
{
    public async Task ProcessAutomationWithEvent(IList<Automation> automations, CancellationToken cancellationToken)
    {
        var automationsToTrigger = new List<Automation>();

        foreach (var automation in automations)
        {
            logger.LogDebug("[Debug] Processing automation with Id: {AutomationId}, Name: {AutomationName}",
                automation.Id, automation.Name);
            if (!automation.IsEnabled)
                continue;

            if (await automationInterpreter.Interpret(automation, cancellationToken))
                automationsToTrigger.Add(automation);
        }

        var resultsToTrigger = automationsToTrigger
            .SelectMany(a => a.Results)
            .ToList();

        if (resultsToTrigger.Count == 0)
            return;

        var operationsWithValues = resultsToTrigger
            .Select(r => TriggerOperationWithValue(r))
            .ToList();

        var eventMessage = new TriggerOperationByAutomationRequest { OperationsWithValues = operationsWithValues };

        await bus.Publish(eventMessage, cancellationToken);
    }

    private TriggerOperationWithValue TriggerOperationWithValue(AutomationResult result)
    {
        return new TriggerOperationWithValue
        {
            OperationId = result.OperationId, 
            Value = result.ValueToSend
        };
    }
}