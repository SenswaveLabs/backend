namespace Senswave.Integration.DataTransfer.MessageOperationProcessed;

public record MessageOperationProcessedEvent
{
    public Guid HomeId { get; set; }
    public Guid OperationId { get; set; }
    public string OperationType { get; set; } = string.Empty;
    public string OperationValue { get; set; } = string.Empty;
}