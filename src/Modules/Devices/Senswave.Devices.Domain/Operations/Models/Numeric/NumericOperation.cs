using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Operations.Models.Numeric;

public class NumericOperation : JsonOperation
{
    public const string TypeFieldName = "numericType";
    public const string RangedFieldName = "numericTypeCheck";

    [JsonPropertyName(TypeFieldName)]
    public bool IsIntegerType { get; set; }

    [JsonPropertyName(RangedFieldName)]
    public bool IsRanged { get; set; }
}
