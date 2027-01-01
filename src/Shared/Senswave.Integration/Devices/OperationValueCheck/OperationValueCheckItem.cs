using System.Text.Json.Nodes;

namespace Senswave.Integration.Devices.OperationValueCheck;

public record OperationValueCheckItem
{
    public Guid OperationId { get; init; } = Guid.Empty;

    // Checked with the payload rules of the operation. An empty list checks only existence and type.
    public IList<JsonValue> Values { get; init; } = [];
}
