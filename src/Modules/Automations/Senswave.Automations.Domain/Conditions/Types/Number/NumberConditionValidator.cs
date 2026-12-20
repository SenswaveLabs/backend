using FluentValidation;

namespace Senswave.Automations.Domain.Conditions.Types.Number;

public class NumberConditionValidator : AbstractValidator<NumberConditionConfiguration>
{
    public NumberConditionValidator()
    {
        RuleFor(x => x.Min).NotNull().Must(x => x is null || double.IsFinite(x.Value));
        RuleFor(x => x.Max).NotNull().Must(x => x is null || double.IsFinite(x.Value));
        RuleFor(x => x).Must(x => x.Min is null || x.Max is null || x.Min < x.Max);
    }
}
