using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Triggers.Types.Operation;

public sealed class OperationTrigger(AutomationTrigger entity, OperationTriggerConfiguration configuration) : ITrigger
{
    private static Error InvalidConfiguration =>
        Error.Validation("InvalidTriggerConfiguration", "Trigger configuration is not valid.");

    public TriggerType Type => TriggerType.Operation;

    public Guid? OperationId => entity.OperationId;

    public async Task<Result> Validate(CancellationToken cancellationToken)
    {
        var validation = await new OperationTriggerValidator().ValidateAsync((entity, configuration), cancellationToken);
        return validation.IsValid ? Result.Success() : Result.Failure(InvalidConfiguration);
    }

    public AutomationTrigger ToEntity() => entity;
}
