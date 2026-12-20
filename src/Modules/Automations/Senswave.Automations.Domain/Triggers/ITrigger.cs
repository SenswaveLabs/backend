using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Triggers;

public interface ITrigger
{
    TriggerType Type { get; }

    Guid? OperationId { get; }

    Task<Result> Validate(CancellationToken cancellationToken);

    AutomationTrigger ToEntity();
}
