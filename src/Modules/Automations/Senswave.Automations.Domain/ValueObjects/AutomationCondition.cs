using Senswave.Automations.Domain.Enums;
using System.Text.Json;

namespace Senswave.Automations.Domain.ValueObjects;

public class AutomationCondition
{
    public Guid OperationId { get; set; }
    public AutomationConditionType ConditionType { get; set; }
    
    /*
     Examples of ConditionConfiguration for different types of conditions
     * Boolean -> {"isOn": "true"}
     * Numeric -> {"minValue": 21, "maxValue" : 37}
     * TextCondition -> {"requiredValue": żółć}
     */
    public JsonDocument ConditionConfiguration { get; set; }
}
