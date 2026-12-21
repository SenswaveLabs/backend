using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Entities;

public class AutomationTrigger : AuditableEntity
{
    public Automation Automation { get; set; } = null!;

    public TriggerType Type { get; set; }

    public Guid? OperationId { get; set; }

    public JsonObject Configuration { get; set; } = [];

    public string? LastValue { get; set; }
}
