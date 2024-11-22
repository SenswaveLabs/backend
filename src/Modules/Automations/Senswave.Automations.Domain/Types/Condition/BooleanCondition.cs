using System.Text.Json.Serialization;
using Senswave.Automations.Domain.Types.Condition;

namespace Senswave.Automations.Domain.Models.Condition;

public class BooleanCondition: BaseCondition
{
    // IsOn value tells if operation should be on or off
    [JsonPropertyName("isOn")]
    public bool IsOn { get; set; }

    private static readonly string On = "true";
    private static readonly string Off = "false";
    
    public override bool Interpret(string operationPayload)
    {
        if (operationPayload == On && IsOn)
            return true;

        if (operationPayload == Off && !IsOn)
            return true;

        return false;
    }
    
}
