namespace Senswave.Integration.DataSource.Events;

public record MessageForProcessing
{
    public Guid BrokerId { get; init; }
    public Guid SubscribtionId { get; init; }
    public string Payload { get; init; }
}
