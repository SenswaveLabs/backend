namespace Senswave.Automations.Domain.Conditions.Types.Option;

public class OptionConditionConfiguration
{
    [JsonPropertyName("values")]
    public List<string>? Values { get; set; }
}
