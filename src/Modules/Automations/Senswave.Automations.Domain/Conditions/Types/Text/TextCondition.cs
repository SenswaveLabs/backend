using FluentValidation;
using Senswave.Automations.Domain.Entities;
using System.Text.Json;

namespace Senswave.Automations.Domain.Conditions.Types.Text;

public sealed class TextCondition(AutomationCondition entity, TextConditionConfiguration configuration)
    : BaseCondition<TextConditionConfiguration>(entity, configuration)
{
    public override IReadOnlyList<string> AllowedOperationTypes => ["Text", "HexColor"];

    public override IReadOnlyList<JsonValue> ValuesToCheck =>
        Configuration.Value is { } value ? [JsonValue.Create(value)] : [];

    protected override IValidator<TextConditionConfiguration> Validator => new TextConditionValidator();

    public override bool Check(JsonValue lastValue) =>
        Configuration.Value is { } expected
        && lastValue.GetValueKind() == JsonValueKind.String
        && lastValue.GetValue<string>() == expected;
}
