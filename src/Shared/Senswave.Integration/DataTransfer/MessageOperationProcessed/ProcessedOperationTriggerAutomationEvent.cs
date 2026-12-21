using System.Text.Json.Nodes;

namespace Senswave.Integration.DataTransfer.MessageOperationProcessed;

public record ProcessedOperationTriggerAutomationEvent
{
    public Guid HomeId { get; set; }
    public Guid OperationId { get; set; }

    /// <summary>
    /// The value that the operation processed. Null when the value is unknown.
    /// </summary>
    public JsonNode? Value { get; set; }
}
