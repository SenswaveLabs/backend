namespace Senswave.Integration.Messaging.FromDevice;

public record MessageReceivedFromDeviceEvent
{
    public Guid BrokerId { get; init; }
    public Guid SubscribtionId { get; init; }
    public string Payload { get; init; }
}
