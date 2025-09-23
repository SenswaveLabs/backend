namespace Senswave.Integration.DataTransfer.MessageOperationProcessed;

public record MessageOperationProcessedEvent
{
    public Guid HomeId { get; set; }
    public Guid OperationId { get; set; }
}