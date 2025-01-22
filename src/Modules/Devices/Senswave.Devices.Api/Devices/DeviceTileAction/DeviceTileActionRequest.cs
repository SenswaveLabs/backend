using System.Text.Json.Nodes;

namespace Senswave.Devices.Api.Devices.DeviceTileAction;

public class DeviceTileActionRequest
{
    public JsonNode Value { get; set; } = string.Empty;
}
