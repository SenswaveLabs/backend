using FluentValidation;
using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Triggers.Types.Operation;

public class OperationTriggerValidator : AbstractValidator<(AutomationTrigger Entity, OperationTriggerConfiguration Configuration)>
{
    public OperationTriggerValidator()
    {
        RuleFor(x => x.Entity.OperationId).NotNull().NotEqual(Guid.Empty);
    }
}
