namespace Senswave.Integration.Messaging.FromDevice;

public class MessageReceivedEvent
{
    public Guid BrokerId { get; init; }
    public string Topic { get; init; }
    public string Payload { get; init; }
}
