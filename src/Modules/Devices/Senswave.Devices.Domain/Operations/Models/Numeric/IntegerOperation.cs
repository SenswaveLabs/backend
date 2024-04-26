using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Operations.Models.Numeric;

public class IntegerOperation : NumericOperation
{
    public const string MinimalValueName = "minNumericValue";
    public const string MaximalValueName = "maxNumericValue";

    [JsonPropertyName(MinimalValueName)]
    public int Minimal { get; set; }

    [JsonPropertyName(MaximalValueName)]
    public int Maximal { get; set; }
}
