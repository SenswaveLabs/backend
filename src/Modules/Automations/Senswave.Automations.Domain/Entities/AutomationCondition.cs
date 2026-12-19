using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Entities;

public class AutomationCondition : AuditableEntity
{
    public Automation Automation { get; set; } = null!;

    public Guid OperationId { get; set; }

    public ConditionType Type { get; set; }

    /*
     * Boolean -> {"value": true}
     * Number  -> {"min": 21, "max": 37}
     * Text    -> {"value": "żółć"}
     * Option  -> {"values": ["Eco", "Comfort"]}
     */
    public JsonObject Configuration { get; set; } = [];
}
