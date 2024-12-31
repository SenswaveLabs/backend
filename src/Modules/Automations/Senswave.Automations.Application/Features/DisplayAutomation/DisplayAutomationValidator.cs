using FluentValidation;

namespace Senswave.Automations.Application.Features.DisplayAutomation;

public class DisplayAutomationValidator : AbstractValidator<DisplayAutomationQuery>
{
    public DisplayAutomationValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.AutomationId)
            .NotEmpty();
    }
}