using FluentValidation;
using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Conditions.Types.Option;

public sealed class OptionCondition(AutomationCondition entity, OptionConditionConfiguration configuration)
    : BaseCondition<OptionConditionConfiguration>(entity, configuration)
{
    public override IReadOnlyList<string> AllowedOperationTypes => ["Options"];

    public override IReadOnlyList<JsonValue> ValuesToCheck => [.. Configuration.Values ?? []];

    protected override IValidator<OptionConditionConfiguration> Validator => new OptionConditionValidator();

    public override bool Check(JsonValue lastValue) =>
        Configuration.Values is { } values && values.Any(value => JsonNode.DeepEquals(value, lastValue));
}
