using FluentValidation;
using Senswave.Automations.Domain.Enums;
using Senswave.Shared.Consts;

namespace Senswave.Automations.Application.Features.PatchAutomation;

public class PatchAutomationValidator : AbstractValidator<PatchAutomationCommand>
{
    public PatchAutomationValidator()
    {
        RuleFor(x => x.AutomationId)
            .NotEmpty();
        
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.Name))
            .Length(EntitiesConst.Names.MinLength, EntitiesConst.Names.MaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Description)
            .MaximumLength(EntitiesConst.Descriptions.MaxLength);

        RuleFor(x => x.Icon)
            .MaximumLength(EntitiesConst.Icons.NameLength);
        
        RuleForEach(x => x.Conditions)
            .ChildRules(condition =>
            {
                condition.RuleFor(x => x.OperationId)
                    .NotEmpty();
                condition.RuleFor(x => x.ConditionType)
                    .NotEqual(ConditionType.None);
                condition.RuleFor(x => x.ConditionConfiguration)
                    .NotEmpty();
            });

        RuleForEach(x => x.Results)
            .ChildRules(result =>
            {
                result.RuleFor(x => x.OperationId)
                    .NotEmpty();
                result.RuleFor(x => x.ValueToSend)
                    .NotEmpty();
            });
    }
}