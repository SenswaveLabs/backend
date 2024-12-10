using FluentValidation;

namespace Senswave.Automations.Application.Features.EnableAutomation;

public class EnableAutomationValidator : AbstractValidator<EnableAutomationCommand>
{
    public EnableAutomationValidator()
    {
        RuleFor(x => x.AutomationId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.IsEnabled)
            .NotNull();
    }
}