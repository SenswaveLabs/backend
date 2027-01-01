using Senswave.Automations.Domain.Conditions;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.OperationValueCheck;

namespace Senswave.Automations.Application.Services;

public class AutomationConditionService(
    ConditionFactory conditionFactory,
    IRequestClient<OperationValueCheckRequest> operationValueCheckClient) : IAutomationConditionService
{
    public async Task<Result<List<AutomationCondition>>> Prepare(IReadOnlyCollection<AutomationCondition> drafts, CancellationToken cancellationToken)
    {
        if (drafts.Count == 0)
            return Result<List<AutomationCondition>>.Success([]);

        var conditions = new List<ICondition>();

        foreach (var draft in drafts)
        {
            var condition = await conditionFactory.TryInitialize(draft.OperationId, draft.Type, draft.Configuration, cancellationToken);

            if (condition.IsFailure)
                return Result<List<AutomationCondition>>.Failure(AutomationValueErrors.InvalidConditionConfiguration);

            conditions.Add(condition.Data);
        }

        var response = await operationValueCheckClient.GetResponse<OperationValueCheckResponse>(
            new OperationValueCheckRequest
            {
                Checks = [.. conditions.Select(x => new OperationValueCheckItem { OperationId = x.OperationId, Values = [.. x.ValuesToCheck] })]
            },
            cancellationToken);

        foreach (var (condition, check) in conditions.Zip(response.Message.Results))
        {
            if (!check.OperationExists)
                return Result<List<AutomationCondition>>.Failure(AutomationValueErrors.OperationNotFound);

            if (!condition.AllowedOperationTypes.Contains(check.OperationType))
                return Result<List<AutomationCondition>>.Failure(AutomationValueErrors.ConditionNotSupportedForOperation);

            if (!check.AreValuesValid)
                return Result<List<AutomationCondition>>.Failure(AutomationValueErrors.ValueNotAcceptedByOperation);
        }

        return Result<List<AutomationCondition>>.Success([.. conditions.Select(x => x.ToEntity())]);
    }
}
