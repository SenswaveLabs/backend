using Senswave.Automations.Domain.Enums;
using System.Text.Json;

namespace Senswave.Automations.Domain.ValueObjects;

public class AutomationCondition
{
    public ConditionType ConditionType { get; set; }

    public JsonDocument ConditionConfiguration { get; set; }
}
