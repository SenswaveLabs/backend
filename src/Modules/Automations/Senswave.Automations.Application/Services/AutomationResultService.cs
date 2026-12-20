using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Results;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.OperationValueCheck;

namespace Senswave.Automations.Application.Services;

public class AutomationResultService(
    ResultFactory resultFactory,
    IRequestClient<OperationValueCheckRequest> operationValueCheckClient) : IAutomationResultService
{
    public async Task<Result<AutomationResult>> Prepare(AutomationResult draft, CancellationToken cancellationToken)
    {
        var result = await resultFactory.TryInitialize(draft.Type, draft.OperationId, draft.Configuration, cancellationToken);

        if (result.IsFailure)
            return Result<AutomationResult>.Failure(AutomationValueErrors.InvalidResultConfiguration);

        if (result.Data.OperationId is not { } operationId)
            return Result<AutomationResult>.Success(result.Data.ToEntity());

        var check = await operationValueCheckClient.GetResponse<OperationValueCheckResponse>(
            new OperationValueCheckRequest { OperationId = operationId, Values = [.. result.Data.ValuesToCheck] },
            cancellationToken);

        if (check.Message.IsFailure)
            return Result<AutomationResult>.Failure(AutomationValueErrors.OperationNotFound);

        if (!check.Message.AreValuesValid)
            return Result<AutomationResult>.Failure(AutomationValueErrors.ValueNotAcceptedByOperation);

        return Result<AutomationResult>.Success(result.Data.ToEntity());
    }
}
