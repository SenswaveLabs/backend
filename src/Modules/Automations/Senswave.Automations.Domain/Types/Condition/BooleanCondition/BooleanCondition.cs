using System.Text.Json.Serialization;

namespace Senswave.Automations.Domain.Types.Condition.BooleanCondition;

public class BooleanCondition: BaseCondition
{
    // IsOn value tells if operation should be on or off
    [JsonPropertyName("isOn")]
    public bool? IsOn { get; set; }

    private static readonly string On = "true";
    private static readonly string Off = "false";
    
    public override bool Interpret(string operationPayload)
    {
        // In this stage it should not be null. It just another bullet-prof
        if (IsOn == null)
            return false;
        
        if (operationPayload == On && IsOn.Value)
            return true;

        if (operationPayload == Off && !IsOn.Value)
            return true;

        return false;
    }
    
}
