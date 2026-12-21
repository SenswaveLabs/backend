using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Results;
using Senswave.Automations.Domain.Results.Types.Operation;
using Senswave.Automations.Domain.Runs;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Domain.Triggers;
using Senswave.Automations.Domain.Triggers.Types.Operation;
using Senswave.Integration.Automations.TriggerOperationEvent;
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
    IPublishMessageBus bus) : IAutomationActionService
{
    public async Task ProcessAutomationWithEvent(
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
            try
            {
                var executed = await Execute(candidate.Id, operationId, value, cancellationToken);

                if (executed.IsSuccess)
                    automationsThatRan.Add(executed.Data);
            }
            catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                // The transaction of this automation was rolled back. The others still run,
                // and the runs that were already allowed are still published below.
                logger.LogError(ex, "[Automation: {automation}] Failed to process automation.", candidate.Id);
            }
        }

        await SendResultsToDevices(automationsThatRan, cancellationToken);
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
        var trigger = FindTrigger(automation, operationId);

        if (trigger.IsFailure)
            return Result<Automation>.Failure(trigger.Errors);

        if (!trigger.Data.TryFire(value))
        {
            logger.LogDebug("[Automation: {automation}] [Operation: {operation}] Value did not change, skipping.",
                automationId, operationId);
            return Result<Automation>.Failure(AutomationRunErrors.ValueNotChanged);
        }

        // From here every way out commits, so the new value stays saved when the run does not happen.
        await unitOfWork.Save(cancellationToken);

        var run = await CheckConditions(automation, cancellationToken);

        if (run.IsSuccess)
            run = await CountRun(automation, cancellationToken);

        await transaction.Commit(cancellationToken);

        return run.IsSuccess
            ? Result<Automation>.Success(automation)
            : Result<Automation>.Failure(run.Errors);
    }

    private Result<OperationTrigger> FindTrigger(Automation automation, Guid operationId)
    {
        if (!automation.IsEnabled)
        {
            logger.LogDebug("[Automation: {automation}] Automation is disabled, skipping.", automation.Id);
            return Result<OperationTrigger>.Failure(AutomationRunErrors.Disabled);
        }

        var entity = automation.Triggers.FirstOrDefault(x => x.OperationId == operationId);

        if (entity is null)
        {
            logger.LogDebug("[Automation: {automation}] Automation has no trigger on operation {operation}, skipping.",
                automation.Id, operationId);
            return Result<OperationTrigger>.Failure(AutomationRunErrors.NoTrigger);
        }

        var created = triggerFactory.Create(entity);

        if (created.IsSuccess && created.Data is OperationTrigger trigger)
            return Result<OperationTrigger>.Success(trigger);

        logger.LogWarning("[AutomationTrigger: {triggerId}] Skipping a trigger that cannot be created.", entity.Id);
        return Result<OperationTrigger>.Failure(AutomationRunErrors.InvalidTrigger);
    }

    private async Task<Result> CheckConditions(Automation automation, CancellationToken cancellationToken)
    {
        if (await automationInterpreter.Interpret(automation, cancellationToken))
            return Result.Success();

        logger.LogDebug("[Automation: {automation}] Conditions are not met, skipping.", automation.Id);
        return Result.Failure(AutomationRunErrors.ConditionsNotMet);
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

    private async Task SendResultsToDevices(List<Automation> automations, CancellationToken cancellationToken)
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

        await bus.Publish(new ExternalDeviceActionRequest { OperationsWithValues = operationsWithValues }, cancellationToken);
    }
}
