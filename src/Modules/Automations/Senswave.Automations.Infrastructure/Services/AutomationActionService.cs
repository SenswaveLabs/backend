using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Results;
using Senswave.Automations.Domain.Results.Types.Operation;
using Senswave.Automations.Domain.Runs;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Domain.Triggers;
using Senswave.Automations.Infrastructure.Diagnostics;
using Senswave.Integration.Automations.TriggerOperationEvent;
using System.Diagnostics;
using System.Text.Json.Nodes;

namespace Senswave.Automations.Infrastructure.Services;

internal sealed class AutomationActionService(
    ILogger<AutomationActionService> logger,
    IAutomationInterpreter automationInterpreter,
    IAutomationUnitOfWork unitOfWork,
    IOptions<AutomationOptions> options,
    TimeProvider timeProvider,
    TriggerFactory triggerFactory,
    ResultFactory resultFactory,
    AutomationsMetrics metrics,
    IPublishMessageBus bus) : IAutomationActionService
{
    public async Task ProcessAutomationWithEvent(
        Guid homeId,
        IList<Automation> automations,
        Guid operationId,
        JsonNode? value,
        CancellationToken cancellationToken)
    {
        // A missing value says nothing about the operation, so it must not count as a change.
        if (value is null)
        {
            logger.LogDebug("[Operation: {operation}] Event has no value, skipping.", operationId);
            return;
        }

        var automationsThatRan = new List<Automation>();

        foreach (var candidate in automations)
        {
            var startedAt = Stopwatch.GetTimestamp();

            try
            {
                var executed = await Execute(candidate.Id, operationId, value, cancellationToken);

                metrics.RecordRun(executed, Stopwatch.GetElapsedTime(startedAt));

                if (executed.IsSuccess)
                    automationsThatRan.Add(executed.Data);
            }
            catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                // The transaction of this automation was rolled back. The others still run,
                // and the runs that were already allowed are still published below.
                logger.LogError(ex, "[Automation: {automation}] Failed to process automation.", candidate.Id);
                metrics.RecordException(Stopwatch.GetElapsedTime(startedAt));
            }
        }

        await SendResultsToDevices(homeId, automationsThatRan, cancellationToken);
    }

    private async Task<Result<Automation>> Execute(Guid automationId, Guid operationId, JsonNode value, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.Begin(cancellationToken);

        var locked = await unitOfWork.LockAutomation(automationId, cancellationToken);

        if (locked.IsFailure)
        {
            logger.LogDebug("[Automation: {automation}] Automation no longer exists, skipping.", automationId);
            return locked;
        }

        var automation = locked.Data;
        var trigger = automation.GetTrigger(operationId, triggerFactory);

        if (trigger.IsFailure)
        {
            logger.LogDebug("[Automation: {automation}] [Operation: {operation}] No trigger to fire: {reason}, skipping.",
                automationId, operationId, trigger.Errors[0].Code);
            return Result<Automation>.Failure(trigger.Errors);
        }

        if (!trigger.Data.TryFire(value))
        {
            logger.LogDebug("[Automation: {automation}] [Operation: {operation}] Value did not change, skipping.",
                automationId, operationId);
            return Result<Automation>.Failure(AutomationRunErrors.ValueNotChanged);
        }

        // From here every way out commits, so the new value stays saved when the run does not happen.
        await unitOfWork.Save(cancellationToken);

        var run = CheckEnabled(automation);

        if (run.IsSuccess)
            run = await CheckConditions(automation, cancellationToken);

        if (run.IsSuccess)
            run = await CountRun(automation, cancellationToken);

        await transaction.Commit(cancellationToken);

        return run.IsSuccess
            ? Result<Automation>.Success(automation)
            : Result<Automation>.Failure(run.Errors);
    }

    // A disabled automation still stores the value above. Otherwise it would run on the first
    // message after it is enabled, although the value changed while it was disabled.
    private Result CheckEnabled(Automation automation)
    {
        if (automation.IsEnabled)
            return Result.Success();

        logger.LogDebug("[Automation: {automation}] Automation is disabled, skipping.", automation.Id);
        return Result.Failure(AutomationRunErrors.Disabled);
    }

    private async Task<Result> CheckConditions(Automation automation, CancellationToken cancellationToken)
    {
        var conditions = await automationInterpreter.Interpret(automation, cancellationToken);

        if (conditions.IsFailure)
        {
            logger.LogDebug("[Automation: {automation}] Conditions are not met: {reason}, skipping.",
                automation.Id, conditions.Errors[0].Code);
        }

        return conditions;
    }

    private async Task<Result> CountRun(Automation automation, CancellationToken cancellationToken)
    {
        var run = new AutomationRun(automation, timeProvider.GetUtcNow().UtcDateTime, options.Value.Limits);

        var allowed = run.CheckAutomation();

        if (allowed.IsSuccess)
        {
            await unitOfWork.LockHome(automation.HomesReference, cancellationToken);
            allowed = run.Complete();
        }

        if (allowed.IsFailure)
        {
            logger.LogInformation("[Automation: {automation}] Run blocked by a limit: {reason}.",
                automation.Id, allowed.Errors[0].Code);
            return allowed;
        }

        await unitOfWork.Save(cancellationToken);

        logger.LogInformation("[Automation: {automation}] Automation runs.", automation.Id);
        return Result.Success();
    }

    private async Task SendResultsToDevices(Guid homeId, List<Automation> automations, CancellationToken cancellationToken)
    {
        var operationsWithValues = new List<TriggerOperationWithValue>();

        foreach (var result in automations.SelectMany(a => a.Results))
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
        {
            logger.LogDebug("No automation results to run.");
            return;
        }

        await bus.Publish(
            new ExternalDeviceActionRequest { HomeId = homeId, OperationsWithValues = operationsWithValues },
            cancellationToken);
    }
}
