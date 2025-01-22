using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Operations.Types.Integer;

public class IntegerOperationConfiguration : BaseOperationConfiguration
{
    [JsonPropertyName("ranged")]
    public bool Ranged { get; set; }

    [JsonPropertyName("min")]
    public int Min { get; set; }

    [JsonPropertyName("max")]
    public int Max { get; set; }
}
