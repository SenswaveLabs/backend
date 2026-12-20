using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Domain.Triggers;
using Senswave.Integration.Devices.LastOperationValue;
using Senswave.Integration.Devices.OperationValueCheck;

namespace Senswave.Automations.Application.Services;

public class AutomationTriggerService(
    TriggerFactory triggerFactory,
    IRequestClient<OperationValueCheckRequest> operationValueCheckClient,
    IRequestClient<LastOperationValueRequest> lastOperationValueClient) : IAutomationTriggerService
{
    public async Task<Result<AutomationTrigger>> Prepare(AutomationTrigger draft, CancellationToken cancellationToken)
    {
        var trigger = await triggerFactory.TryInitialize(draft.Type, draft.OperationId, draft.Configuration, cancellationToken);

        if (trigger.IsFailure)
            return Result<AutomationTrigger>.Failure(AutomationValueErrors.InvalidTriggerConfiguration);

        var entity = trigger.Data.ToEntity();

        if (trigger.Data.OperationId is not { } operationId)
            return Result<AutomationTrigger>.Success(entity);

        // The last value request fails both for a missing operation and for one without values,
        // so existence is checked first and a failed last value then means "no value yet".
        var check = await operationValueCheckClient.GetResponse<OperationValueCheckResponse>(
            new OperationValueCheckRequest { OperationId = operationId },
            cancellationToken);

        if (check.Message.IsFailure)
            return Result<AutomationTrigger>.Failure(AutomationValueErrors.OperationNotFound);

        var lastValue = await lastOperationValueClient.GetResponse<LastOperationValueResponse>(
            new LastOperationValueRequest { OperationId = operationId },
            cancellationToken);

        // No value yet: the first value that comes fires the trigger.
        entity.LastValue = lastValue.Message.IsSuccess
            ? TriggerValue.ToComparable(lastValue.Message.LastValue)
            : null;

        return Result<AutomationTrigger>.Success(entity);
    }
}
