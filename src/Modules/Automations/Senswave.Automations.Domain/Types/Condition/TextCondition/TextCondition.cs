using System.Text.Json.Serialization;

namespace Senswave.Automations.Domain.Types.Condition.TextCondition;

public class TextCondition: BaseCondition
{
    [JsonPropertyName("requiredValue")]
    public string? RequiredValue { get; set; }
    
    public override bool Interpret(string operationPayload)
    {
        return operationPayload == RequiredValue;
    }
}
