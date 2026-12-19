namespace Senswave.Automations.Domain.Conditions.Types.Boolean;

public class BooleanConditionConfiguration
{
    [JsonRequired]
    [JsonPropertyName("value")]
    public bool Value { get; set; }
}
