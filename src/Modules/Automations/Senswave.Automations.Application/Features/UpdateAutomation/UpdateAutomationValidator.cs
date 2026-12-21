using Senswave.Abstractions.Entities;

namespace Senswave.Automations.Application.Features.UpdateAutomation;

public class UpdateAutomationValidator : AbstractValidator<UpdateAutomationCommand>
{
    public UpdateAutomationValidator()
    {
        RuleFor(x => x.AutomationId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.Name))
            .Length(AllowedLengths.Names.MinLength, AllowedLengths.Names.MaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Icon)
            .MaximumLength(AllowedLengths.Icons.MaxLength);
    }
}
