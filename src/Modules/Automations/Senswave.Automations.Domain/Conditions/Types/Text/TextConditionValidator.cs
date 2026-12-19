using FluentValidation;

namespace Senswave.Automations.Domain.Conditions.Types.Text;

public class TextConditionValidator : AbstractValidator<TextConditionConfiguration>
{
    public TextConditionValidator()
    {
        RuleFor(x => x.Value).NotEmpty().MaximumLength(AutomationValueLimits.MaxTextLength);
    }
}
