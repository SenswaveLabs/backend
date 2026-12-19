using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Application.Features.PutConditionToAutomation;

public class PutConditionValidator : AbstractValidator<PutConditionCommand>
{
    public PutConditionValidator()
    {
        RuleFor(x => x.AutomationId)
            .NotEmpty();
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.AutomationCondition)
            .NotNull();

        RuleFor(x => x.AutomationCondition!)
            .ChildRules(condition =>
            {
                condition.RuleFor(x => x.OperationId).NotEmpty();
                condition.RuleFor(x => x.Type).NotEqual(ConditionType.Empty).NotEqual(ConditionType.Invalid);
                condition.RuleFor(x => x.Configuration).NotNull();
            })
            .When(x => x.AutomationCondition is not null);
    }
}
