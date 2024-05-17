namespace Senswave.Integration.Messaging.ToDevice;

public class PublishMessageRequest
{
    public Guid DataSourceReferenceId { get; init; }
    public string Payload { get; init; }
}
