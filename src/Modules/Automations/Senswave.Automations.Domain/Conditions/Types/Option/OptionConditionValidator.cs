using FluentValidation;

namespace Senswave.Automations.Domain.Conditions.Types.Option;

public class OptionConditionValidator : AbstractValidator<OptionConditionConfiguration>
{
    public OptionConditionValidator()
    {
        RuleFor(x => x.Values).NotEmpty();
        RuleForEach(x => x.Values).NotEmpty();
        RuleFor(x => x.Values)
            .Must(values => values is null || values.Distinct(StringComparer.Ordinal).Count() == values.Count);
    }
}
