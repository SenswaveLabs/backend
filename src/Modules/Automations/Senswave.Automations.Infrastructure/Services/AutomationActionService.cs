using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Results;
using Senswave.Automations.Domain.Results.Types.Operation;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Automations.TriggerOperationEvent;
using System.Text.Json.Nodes;

namespace Senswave.Automations.Infrastructure.Services;

internal sealed class AutomationActionService(
    ILogger<AutomationActionService> logger,
    IAutomationInterpreter automationInterpreter,
    ICommandAutomationRepository commandRepository,
    IOptions<AutomationOptions> options,
    TimeProvider timeProvider,
    ResultFactory resultFactory,
    IPublishMessageBus bus) : IAutomationActionService
{
    public async Task ProcessAutomationWithEvent(
        IList<Automation> automations,
        Guid operationId,
        JsonNode? value,
        CancellationToken cancellationToken)
    {
        var comparableValue = TriggerValue.ToComparable(value);

        // A missing value says nothing about the operation, so it must not count as a change.
        if (comparableValue is null)
        {
            logger.LogDebug("[Operation: {operation}] Event has no value, skipping.", operationId);
            return;
        }

        var automationsToRun = new List<Automation>();

        foreach (var automation in automations)
        {
            try
            {
                if (await TryRun(automation, operationId, comparableValue, cancellationToken))
                    automationsToRun.Add(automation);
            }
            catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                // The repository rolled back this automation's transaction. The others still run,
                // and the runs that were already allowed are still published below.
                logger.LogError(ex, "[Automation: {automation}] Failed to process automation.", automation.Id);
            }
        }

        var resultsToRun = automationsToRun
            .SelectMany(a => a.Results)
            .ToList();

        if (resultsToRun.Count == 0)
        {
            logger.LogDebug("No automation results to run.");
            return;
        }

        var operationsWithValues = new List<TriggerOperationWithValue>();
        foreach (var result in resultsToRun)
        {
            var created = resultFactory.Create(result);
            if (created.IsSuccess && created.Data is OperationResult { OperationId: { } resultOperationId } operationResult)
            {
                operationsWithValues.Add(new TriggerOperationWithValue { OperationId = resultOperationId, Value = operationResult.Value });
                continue;
            }

            logger.LogWarning("[AutomationResult: {resultId}] Skipping a result that cannot be created.", result.Id);
        }

        if (operationsWithValues.Count == 0)
            return;

        var eventMessage = new ExternalDeviceActionRequest { OperationsWithValues = operationsWithValues };

        await bus.Publish(eventMessage, cancellationToken);
    }

    private async Task<bool> TryRun(Automation automation, Guid operationId, string? value, CancellationToken cancellationToken)
    {
        if (!automation.IsEnabled)
        {
            logger.LogDebug("[Automation: {automation}] Automation is disabled, skipping.", automation.Id);
            return false;
        }

        var trigger = automation.Triggers.FirstOrDefault(x => x.OperationId == operationId);
        if (trigger is null)
        {
            logger.LogDebug("[Automation: {automation}] Automation has no trigger on operation {operation}, skipping.",
                automation.Id, operationId);
            return false;
        }

        var outcome = await commandRepository.TryRunTrigger(
            trigger.Id,
            automation.Id,
            automation.HomeReferenceId,
            value,
            ct => automationInterpreter.Interpret(automation, ct),
            timeProvider.GetUtcNow().UtcDateTime,
            options.Value.Limits,
            cancellationToken);

        switch (outcome)
        {
            case TriggerRunOutcome.Allowed:
                logger.LogInformation("[Automation: {automation}] [Trigger: {trigger}] Automation runs.", automation.Id, trigger.Id);
                return true;

            case TriggerRunOutcome.NotChanged:
                logger.LogDebug("[Automation: {automation}] [Trigger: {trigger}] Value did not change, skipping.",
                    automation.Id, trigger.Id);
                return false;

            case TriggerRunOutcome.ConditionsNotMet:
                logger.LogDebug("[Automation: {automation}] [Trigger: {trigger}] Conditions are not met, skipping.",
                    automation.Id, trigger.Id);
                return false;

            default:
                logger.LogInformation("[Automation: {automation}] [Trigger: {trigger}] Run blocked by a limit: {reason}.",
                    automation.Id, trigger.Id, outcome);
                return false;
        }
    }
}
