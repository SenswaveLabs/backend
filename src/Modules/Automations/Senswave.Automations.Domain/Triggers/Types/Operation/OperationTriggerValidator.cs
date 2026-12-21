using FluentValidation;

namespace Senswave.Automations.Domain.Triggers.Types.Operation;

public class OperationTriggerValidator : AbstractValidator<OperationTriggerConfiguration>
{
    public OperationTriggerValidator()
    {
        RuleFor(x => x.OperationId).NotEqual(Guid.Empty);
    }
}
