using FluentValidation;
using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Results.Types.Operation;

public class OperationResultValidator : AbstractValidator<(AutomationResult Entity, OperationResultConfiguration Configuration)>
{
    public OperationResultValidator()
    {
        RuleFor(x => x.Entity.OperationId).NotNull().NotEqual(Guid.Empty);
        RuleFor(x => x.Configuration.Value).NotNull();
    }
}
