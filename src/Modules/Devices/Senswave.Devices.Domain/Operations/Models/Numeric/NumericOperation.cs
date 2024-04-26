using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Operations.Models.Numeric;

public class NumericOperation : JsonOperation
{
    public const string NumericTypeName = "type";
    public const string RangedFieldName = "numericTypeCheck";


    [JsonPropertyName(NumericTypeName)]
    public bool IsIntegerType { get; set; }

    [JsonPropertyName(RangedFieldName)]
    public bool HasRangeCheck { get; set; }
}
