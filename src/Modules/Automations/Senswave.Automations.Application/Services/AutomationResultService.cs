using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Results;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.OperationValueCheck;

namespace Senswave.Automations.Application.Services;

public class AutomationResultService(
    ResultFactory resultFactory,
    IRequestClient<OperationValueCheckRequest> operationValueCheckClient) : IAutomationResultService
{
    public async Task<Result<List<AutomationResult>>> Prepare(IReadOnlyCollection<AutomationResult> drafts, CancellationToken cancellationToken)
    {
        var results = new List<IAutomationResult>();

        foreach (var draft in drafts)
        {
            var result = await resultFactory.TryInitialize(draft.Type, draft.OperationId, draft.Configuration, cancellationToken);

            if (result.IsFailure)
                return Result<List<AutomationResult>>.Failure(AutomationValueErrors.InvalidResultConfiguration);

            results.Add(result.Data);
        }

        var checks = results
            .Where(x => x.OperationId.HasValue)
            .Select(x => new OperationValueCheckItem { OperationId = x.OperationId!.Value, Values = [.. x.ValuesToCheck] })
            .ToList();

        if (checks.Count > 0)
        {
            var response = await operationValueCheckClient.GetResponse<OperationValueCheckResponse>(
                new OperationValueCheckRequest { Checks = checks },
                cancellationToken);

            foreach (var check in response.Message.Results)
            {
                if (!check.OperationExists)
                    return Result<List<AutomationResult>>.Failure(AutomationValueErrors.OperationNotFound);

                if (!check.AreValuesValid)
                    return Result<List<AutomationResult>>.Failure(AutomationValueErrors.ValueNotAcceptedByOperation);
            }
        }

        return Result<List<AutomationResult>>.Success([.. results.Select(x => x.ToEntity())]);
    }
}
