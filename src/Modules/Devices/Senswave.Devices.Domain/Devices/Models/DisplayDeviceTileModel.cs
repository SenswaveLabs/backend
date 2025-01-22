using Senswave.Devices.Domain.Devices.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Devices.Models;

public class DisplayDeviceTileModel
{
    public DeviceTileType Type { get; set; }

    public JsonNode Value { get; set; }
}
