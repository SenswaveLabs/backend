using Senswave.Automations.Domain.Conditions;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.OperationValueCheck;

namespace Senswave.Automations.Application.Services;

public class AutomationConditionService(
    ConditionFactory conditionFactory,
    IRequestClient<OperationValueCheckRequest> operationValueCheckClient) : IAutomationConditionService
{
    public async Task<Result<AutomationCondition>> Prepare(AutomationCondition draft, CancellationToken cancellationToken)
    {
        var condition = await conditionFactory.TryInitialize(draft.OperationId, draft.Type, draft.Configuration, cancellationToken);

        if (condition.IsFailure)
            return Result<AutomationCondition>.Failure(AutomationValueErrors.InvalidConditionConfiguration);

        var check = await operationValueCheckClient.GetResponse<OperationValueCheckResponse>(
            new OperationValueCheckRequest { OperationId = draft.OperationId, Values = [.. condition.Data.ValuesToCheck] },
            cancellationToken);

        if (check.Message.IsFailure)
            return Result<AutomationCondition>.Failure(AutomationValueErrors.OperationNotFound);

        if (!condition.Data.AllowedOperationTypes.Contains(check.Message.OperationType))
            return Result<AutomationCondition>.Failure(AutomationValueErrors.ConditionNotSupportedForOperation);

        if (!check.Message.AreValuesValid)
            return Result<AutomationCondition>.Failure(AutomationValueErrors.ValueNotAcceptedByOperation);

        return Result<AutomationCondition>.Success(condition.Data.ToEntity());
    }
}
