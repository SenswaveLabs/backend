using System.Text.Json.Nodes;

namespace Senswave.Integration.Devices.OperationValueCheck;

public record OperationValueCheckRequest
{
    public Guid OperationId { get; init; } = Guid.Empty;

    /// <summary>Values to check with the operation's payload rules. An empty list checks only existence and type.</summary>
    public IList<JsonValue> Values { get; init; } = [];
}
