using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Domain.Triggers;
using Senswave.Automations.Domain.Triggers.Types.Operation;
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

        if (trigger.IsFailure || trigger.Data is not OperationTrigger operationTrigger)
            return Result<AutomationTrigger>.Failure(AutomationValueErrors.InvalidTriggerConfiguration);

        // The last value request fails both for a missing operation and for one without values,
        // so existence is checked first and a failed last value then means "no value yet".
        var check = await operationValueCheckClient.GetResponse<OperationValueCheckResponse>(
            new OperationValueCheckRequest { OperationId = operationTrigger.OperationId },
            cancellationToken);

        if (check.Message.IsFailure)
            return Result<AutomationTrigger>.Failure(AutomationValueErrors.OperationNotFound);

        var lastValue = await lastOperationValueClient.GetResponse<LastOperationValueResponse>(
            new LastOperationValueRequest { OperationId = operationTrigger.OperationId },
            cancellationToken);

        operationTrigger.SetInitialValue(lastValue.Message.IsSuccess ? lastValue.Message.LastValue : null);

        return Result<AutomationTrigger>.Success(operationTrigger.ToEntity());
    }
}
