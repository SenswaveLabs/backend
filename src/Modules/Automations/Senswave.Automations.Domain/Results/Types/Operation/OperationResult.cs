using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Results.Types.Operation;

public sealed class OperationResult(AutomationResult entity, OperationResultConfiguration configuration) : IAutomationResult
{
    private static Error InvalidConfiguration =>
        Error.Validation("InvalidResultConfiguration", "Result configuration is not valid.");

    public ResultType Type => ResultType.Operation;

    public Guid? OperationId => entity.OperationId;

    public JsonValue Value => configuration.Value ?? JsonValue.Create(string.Empty);

    public IReadOnlyList<JsonValue> ValuesToCheck => configuration.Value is { } value ? [value] : [];

    public async Task<Result> Validate(CancellationToken cancellationToken)
    {
        var validation = await new OperationResultValidator().ValidateAsync((entity, configuration), cancellationToken);
        return validation.IsValid ? Result.Success() : Result.Failure(InvalidConfiguration);
    }

    public AutomationResult ToEntity() => entity;
}
