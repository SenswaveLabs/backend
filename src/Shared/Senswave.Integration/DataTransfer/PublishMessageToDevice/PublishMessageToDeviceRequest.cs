namespace Senswave.Integration.DataTransfer.PublishMessage;

public record PublishMessageToDeviceRequest
{
    public Guid DataSourceReferenceId { get; init; }
    public string Payload { get; init; }
}
