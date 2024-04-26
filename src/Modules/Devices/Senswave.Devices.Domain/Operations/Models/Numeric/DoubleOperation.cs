using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Operations.Models.Numeric;

public class DoubleOperation : NumericOperation
{
    public const string MinimalValueName = "minNumericValue";
    public const string MaximalValueName = "maxNumericValue";

    [JsonPropertyName(MinimalValueName)]
    public double Minimal { get; set; }

    [JsonPropertyName(MaximalValueName)]
    public double Maximal { get; set; }
}
