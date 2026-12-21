using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Triggers.Types.Operation;

/// <summary>
/// Fires when the value of its operation changes. The last seen value is stored and compared as
/// compact JSON text.
/// </summary>
/// <remarks>
/// Comparing text is valid because equal values always give the same text. Devices turns every
/// payload into a typed value before it sends it: a number becomes a <see cref="double"/> or an
/// <see cref="int"/>, so the payloads <c>1</c>, <c>1.0</c> and <c>1.00</c> all give <c>1</c>; a
/// boolean gives only <c>true</c> or <c>false</c>, whatever the device sent; a text gives one
/// quoted string. No operation type has an object as its value, so the order of properties
/// cannot differ. If Devices ever sends raw payloads or objects, this comparison must change.
/// </remarks>
public sealed class OperationTrigger(AutomationTrigger entity, OperationTriggerConfiguration configuration) : ITrigger
{
    private static Error InvalidConfiguration =>
        Error.Validation("InvalidTriggerConfiguration", "Trigger configuration is not valid.");

    public TriggerType Type => TriggerType.Operation;

    public Guid OperationId => configuration.OperationId;

    public async Task<Result> Validate(CancellationToken cancellationToken)
    {
        var validation = await new OperationTriggerValidator().ValidateAsync(configuration, cancellationToken);
        return validation.IsValid ? Result.Success() : Result.Failure(InvalidConfiguration);
    }

    public AutomationTrigger ToEntity() => entity;

    public void SetInitialValue(JsonNode? value) => entity.LastValue = value?.ToJsonString();

    public bool TryFire(JsonNode value)
    {
        var newValue = value.ToJsonString();

        if (newValue == entity.LastValue)
            return false;

        entity.LastValue = newValue;
        return true;
    }
}
