using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Results.Types.Operation;
using System.Text.Json;

namespace Senswave.Automations.Domain.Results;

public sealed class ResultFactory
{
    private static Error FailedToCreateResult =>
        Error.Validation("InvalidResultConfiguration", "Result configuration is not valid.");

    public Result<IAutomationResult> Create(AutomationResult entity)
    {
        try
        {
            IAutomationResult? result = entity.Type switch
            {
                ResultType.Operation => entity.Configuration.Deserialize<OperationResultConfiguration>() is { } c
                    ? new OperationResult(entity, c)
                    : null,
                _ => null
            };

            return result is null
                ? Result<IAutomationResult>.Failure(FailedToCreateResult)
                : Result<IAutomationResult>.Success(result);
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
        {
            return Result<IAutomationResult>.Failure(FailedToCreateResult);
        }
    }

    public async Task<Result<IAutomationResult>> TryInitialize(
        ResultType type,
        Guid? operationId,
        JsonObject configuration,
        CancellationToken cancellationToken)
    {
        var entity = new AutomationResult
        {
            Type = type,
            OperationId = operationId,
            Configuration = configuration,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var result = Create(entity);
        if (result.IsFailure)
            return result;

        var validation = await result.Data.Validate(cancellationToken);

        return validation.IsFailure ? Result<IAutomationResult>.Failure(FailedToCreateResult) : result;
    }
}
