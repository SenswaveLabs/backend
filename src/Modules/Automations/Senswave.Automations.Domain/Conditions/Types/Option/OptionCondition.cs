using FluentValidation;
using Senswave.Automations.Domain.Entities;
using System.Text.Json;

namespace Senswave.Automations.Domain.Conditions.Types.Option;

public sealed class OptionCondition(AutomationCondition entity, OptionConditionConfiguration configuration)
    : BaseCondition<OptionConditionConfiguration>(entity, configuration)
{
    public override IReadOnlyList<string> AllowedOperationTypes => ["Options"];

    public override IReadOnlyList<JsonValue> ValuesToCheck =>
        [.. (Configuration.Values ?? []).Select(x => JsonValue.Create(x))];

    protected override IValidator<OptionConditionConfiguration> Validator => new OptionConditionValidator();

    public override bool Check(JsonValue lastValue) =>
        Configuration.Values is { } values
        && lastValue.GetValueKind() == JsonValueKind.String
        && values.Contains(lastValue.GetValue<string>(), StringComparer.Ordinal);
}
