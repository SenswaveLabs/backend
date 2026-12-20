using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Entities;

public class AutomationTrigger : AuditableEntity
{
    public Automation Automation { get; set; } = null!;

    public TriggerType Type { get; set; }

    /// <summary>Required for <see cref="TriggerType.Operation"/>; the operation whose change evaluates the automation.</summary>
    public Guid? OperationId { get; set; }

    /*
     * Operation -> {}
     */
    public JsonObject Configuration { get; set; } = [];

    /// <summary>The last value of the operation that the automation saw, as compact JSON.</summary>
    public string? LastValue { get; set; }
}
