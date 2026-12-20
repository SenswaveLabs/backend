using FluentValidation;
using Senswave.Automations.Domain.Entities;
using System.Text.Json;

namespace Senswave.Automations.Domain.Conditions.Types.Boolean;

public sealed class BooleanCondition(AutomationCondition entity, BooleanConditionConfiguration configuration)
    : BaseCondition<BooleanConditionConfiguration>(entity, configuration)
{
    public override IReadOnlyList<string> AllowedOperationTypes => ["Boolean"];

    public override IReadOnlyList<JsonValue> ValuesToCheck => [JsonValue.Create(Configuration.Value)];

    protected override IValidator<BooleanConditionConfiguration> Validator => new BooleanConditionValidator();

    public override bool Check(JsonValue lastValue) =>
        lastValue.GetValueKind() is JsonValueKind.True or JsonValueKind.False
        && lastValue.GetValue<bool>() == Configuration.Value;
}
