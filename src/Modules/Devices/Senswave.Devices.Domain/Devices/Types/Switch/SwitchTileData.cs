using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Devices.Types.Switch;

public class SwitchTileData
{
    [JsonPropertyName("state")]
    public string State { get; set; }
}
