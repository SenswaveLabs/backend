namespace Senswave.Integration.Devices.Events;

public class SendMessageToDevice
{
    public Guid SubscribtionId { get; init; }
    public string Payload { get; init; }
}
