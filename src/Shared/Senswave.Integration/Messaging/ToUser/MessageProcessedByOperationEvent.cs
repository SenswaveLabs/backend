namespace Senswave.Integration.Messaging.ToUser;

public class MessageProcessedByOperationEvent
{
    public Guid HomeId { get; set; }
    public Guid OperationId { get; set; }
    public string OperationType { get; set; } = string.Empty;
    public string OperationValue { get; set; } = string.Empty;
}
