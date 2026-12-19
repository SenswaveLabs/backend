namespace Senswave.Automations.Domain.Conditions.Types.Number;

public class NumberConditionConfiguration
{
    [JsonPropertyName("min")]
    public double? Min { get; set; }

    [JsonPropertyName("max")]
    public double? Max { get; set; }
}
