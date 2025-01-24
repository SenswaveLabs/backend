using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Operations.Types.Integer;

public class IntegerOperationConfiguration : BaseOperationConfiguration
{
    [JsonPropertyName("ranged")]
    public bool Ranged { get; set; } = false;

    [JsonPropertyName("min")]
    public int Min { get; set; } = 0;

    [JsonPropertyName("max")]
    public int Max { get; set; } = 0;
}
