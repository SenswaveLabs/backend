using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Application.Features.PutTriggerToAutomation;

public class PutTriggerValidator : AbstractValidator<PutTriggerCommand>
{
    public PutTriggerValidator()
    {
        RuleFor(x => x.AutomationId)
            .NotEmpty();
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.AutomationTrigger)
            .NotNull();

        RuleFor(x => x.AutomationTrigger!)
            .ChildRules(trigger =>
            {
                trigger.RuleFor(x => x.Type).NotEqual(TriggerType.Empty).NotEqual(TriggerType.Invalid);
                // An operation trigger without an operation is a bad request, not a missing operation.
                // NotEmpty would accept Guid.Empty here, because the default of Guid? is null.
                trigger.RuleFor(x => x.OperationId).NotNull().NotEqual(Guid.Empty).When(x => x.Type == TriggerType.Operation);
                trigger.RuleFor(x => x.Configuration).NotNull();
            })
            .When(x => x.AutomationTrigger is not null);
    }
}
