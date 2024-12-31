namespace Senswave.Devices.Api.Operations.Features.CreateOperation;

public class CreateOperationRequest
{
    public Guid DeviceId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string OperationType { get; set; } = string.Empty;
    public string OperationConfiguration { get; set; } = "{}";

    public string Topic { get; set; } = string.Empty;
}