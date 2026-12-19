using FluentValidation;
using System.Text.Json;

namespace Senswave.Automations.Domain.Conditions.Types.Option;

public class OptionConditionValidator : AbstractValidator<OptionConditionConfiguration>
{
    public OptionConditionValidator()
    {
        RuleFor(x => x.Values).NotEmpty();
        RuleFor(x => x.Values!.Count).LessThanOrEqualTo(AutomationValueLimits.MaxOptions).When(x => x.Values is not null);
        RuleForEach(x => x.Values).Must(IsOptionValue);
        RuleFor(x => x.Values)
            .Must(values => values!.Select(x => x.ToJsonString()).Distinct(StringComparer.Ordinal).Count() == values!.Count)
            .When(x => x.Values is not null && x.Values.All(v => v is not null));
    }

    private static bool IsOptionValue(JsonValue? value) => value?.GetValueKind() switch
    {
        JsonValueKind.String => value.GetValue<string>().Length is >= 1 and <= AutomationValueLimits.MaxOptionLength,
        JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => true,
        _ => false
    };
}
