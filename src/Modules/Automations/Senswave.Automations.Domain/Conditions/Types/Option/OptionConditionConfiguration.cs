namespace Senswave.Automations.Domain.Conditions.Types.Option;

public class OptionConditionConfiguration
{
    [JsonPropertyName("values")]
    public List<JsonValue>? Values { get; set; }
}
