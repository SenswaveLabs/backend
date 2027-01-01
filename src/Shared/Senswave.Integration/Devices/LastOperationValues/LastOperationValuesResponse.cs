using Senswave.Integration.Shared;
using System.Text.Json.Nodes;

namespace Senswave.Integration.Devices.LastOperationValues;

public record LastOperationValuesResponse : BaseInternalResponse
{
    public Dictionary<Guid, JsonNode> LastValues { get; set; } = [];
}
