using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Operations.Models.Numeric;

public class NumericOperation : JsonOperation
{
    public const string TypeFieldName = "type";
    public const string RangedFieldName = "numericTypeCheck";

    public const string RangedType = "ranged";
    public const string IntegerType = "int";
    public const string DoubleType = "DOUBLE";

    [JsonPropertyName(TypeFieldName)]
    public string IsIntegerType { get; set; }

    [JsonPropertyName(RangedFieldName)]
    public string HasRangeCheck { get; set; }
}
