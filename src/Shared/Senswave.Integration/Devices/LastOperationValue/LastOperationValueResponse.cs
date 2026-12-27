using Senswave.Integration.Shared;
using System.Text.Json.Nodes;

namespace Senswave.Integration.Devices.LastOperationValue;

public record LastOperationValueResponse : BaseInternalResponse
{
    public Guid HomeId { get; set; } = Guid.Empty;

    public JsonNode LastValue { get; set; } = JsonValue.Create("");
}
