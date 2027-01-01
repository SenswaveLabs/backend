using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Domain.Triggers;
using Senswave.Automations.Domain.Triggers.Types.Operation;
using Senswave.Integration.Devices.LastOperationValues;
using Senswave.Integration.Devices.OperationValueCheck;

namespace Senswave.Automations.Application.Services;

public class AutomationTriggerService(
    TriggerFactory triggerFactory,
    IRequestClient<OperationValueCheckRequest> operationValueCheckClient,
    IRequestClient<LastOperationValuesRequest> lastOperationValuesClient) : IAutomationTriggerService
{
    public async Task<Result<List<AutomationTrigger>>> Prepare(IReadOnlyCollection<AutomationTrigger> drafts, CancellationToken cancellationToken)
    {
        if (drafts.Count == 0)
            return Result<List<AutomationTrigger>>.Success([]);

        var triggers = new List<OperationTrigger>();

        foreach (var draft in drafts)
        {
            var trigger = await triggerFactory.TryInitialize(draft.Type, draft.OperationId, draft.Configuration, cancellationToken);

            if (trigger.IsFailure || trigger.Data is not OperationTrigger operationTrigger)
                return Result<List<AutomationTrigger>>.Failure(AutomationValueErrors.InvalidTriggerConfiguration);

            triggers.Add(operationTrigger);
        }

        // The last values have no entry both for a missing operation and for one without values,
        // so existence is checked first and a missing entry then means "no value yet".
        var checks = await operationValueCheckClient.GetResponse<OperationValueCheckResponse>(
            new OperationValueCheckRequest { Checks = [.. triggers.Select(x => new OperationValueCheckItem { OperationId = x.OperationId })] },
            cancellationToken);

        if (checks.Message.Results.Any(x => !x.OperationExists))
            return Result<List<AutomationTrigger>>.Failure(AutomationValueErrors.OperationNotFound);

        var lastValues = await lastOperationValuesClient.GetResponse<LastOperationValuesResponse>(
            new LastOperationValuesRequest { OperationIds = [.. triggers.Select(x => x.OperationId)] },
            cancellationToken);

        foreach (var trigger in triggers)
            trigger.SetInitialValue(lastValues.Message.LastValues.GetValueOrDefault(trigger.OperationId));

        return Result<List<AutomationTrigger>>.Success([.. triggers.Select(x => x.ToEntity())]);
    }
}
