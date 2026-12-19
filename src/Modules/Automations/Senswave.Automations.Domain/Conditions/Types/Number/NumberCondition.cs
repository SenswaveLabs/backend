using FluentValidation;
using Senswave.Automations.Domain.Entities;
using System.Text.Json;

namespace Senswave.Automations.Domain.Conditions.Types.Number;

public sealed class NumberCondition(AutomationCondition entity, NumberConditionConfiguration configuration)
    : BaseCondition<NumberConditionConfiguration>(entity, configuration)
{
    public override IReadOnlyList<string> AllowedOperationTypes => ["Number", "Integer"];

    public override IReadOnlyList<JsonValue> ValuesToCheck =>
        [.. new[] { Configuration.Min, Configuration.Max }.Where(x => x.HasValue).Select(x => JsonValue.Create(x!.Value))];

    protected override IValidator<NumberConditionConfiguration> Validator => new NumberConditionValidator();

    public override bool Check(JsonValue lastValue)
    {
        if (Configuration.Min is not { } min || Configuration.Max is not { } max)
            return false;

        if (lastValue.GetValueKind() != JsonValueKind.Number)
            return false;

        var value = lastValue.GetValue<double>();
        return min <= value && value <= max;
    }
}
