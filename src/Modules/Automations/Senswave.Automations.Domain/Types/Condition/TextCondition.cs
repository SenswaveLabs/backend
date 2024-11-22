using System.Text.Json.Serialization;
using Senswave.Automations.Domain.Types.Condition;

namespace Senswave.Automations.Domain.Models;

public class TextCondition: BaseCondition
{
    [JsonPropertyName("requiredValue")]
    public string RequiredValue { get; set; }
    
    public override bool Interpret(string operationPayload)
    {
        return operationPayload == RequiredValue;
    }
}
