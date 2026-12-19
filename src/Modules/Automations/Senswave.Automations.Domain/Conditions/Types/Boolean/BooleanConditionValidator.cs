using FluentValidation;

namespace Senswave.Automations.Domain.Conditions.Types.Boolean;

public class BooleanConditionValidator : AbstractValidator<BooleanConditionConfiguration>
{
    public BooleanConditionValidator()
    {
        RuleFor(x => x.Value).NotNull();
    }
}
