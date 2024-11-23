using System.Text.Json.Serialization;

namespace Senswave.Automations.Domain.Types.Condition.NumericCondition;

public class NumericCondition: BaseCondition
{
    [JsonPropertyName("minValue")]
    public double? Min { get; set; }
    
    [JsonPropertyName("maxValue")]
    public double? Max { get; set; }

    public override bool Interpret(string operationPayload)
    {
        if (!Min.HasValue)
            Min = Double.NegativeInfinity;

        if (!Max.HasValue)
            Max = Double.PositiveInfinity;
        
        if (double.TryParse(operationPayload, out double result))
        {
            if (Min > result || Max < result)
                return false;
            
            return true;
        }

        return false;
    }
}
