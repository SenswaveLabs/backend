using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Application.Features.PutTriggerToAutomation;

public class PutTriggerCommand : ICommand
{
    public AutomationTrigger? AutomationTrigger { get; set; } = null;
    public Guid AutomationId { get; set; } = Guid.Empty;

    public Guid UserId { get; set; } = Guid.Empty;
}
