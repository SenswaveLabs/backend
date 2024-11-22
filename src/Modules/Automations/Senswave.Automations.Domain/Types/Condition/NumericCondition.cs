using System.Text.Json.Serialization;
using Senswave.Automations.Domain.Types.Condition;

namespace Senswave.Automations.Domain.Models;

public class NumericCondition: BaseCondition
{
    [JsonPropertyName("minValue")]
    public double Min { get; set; }
    
    [JsonPropertyName("maxValue")]
    public double Max { get; set; }

    public override bool Interpret(string operationPayload)
    {
        if (double.TryParse(operationPayload, out double result))
        {
            if (Min > result || Max < result)
                return false;
            
            return true;
        }

        return false;
    }
}
