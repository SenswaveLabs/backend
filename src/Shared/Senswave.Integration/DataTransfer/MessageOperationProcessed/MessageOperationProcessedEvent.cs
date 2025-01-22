using System.Text.Json.Nodes;

namespace Senswave.Integration.DataTransfer.MessageOperationProcessed;

public record MessageOperationProcessedEvent
{
    public Guid HomeId { get; set; }
    public Guid OperationId { get; set; }
    public string Type { get; set; } = string.Empty;
    public JsonNode Value { get; set; } = string.Empty;
}