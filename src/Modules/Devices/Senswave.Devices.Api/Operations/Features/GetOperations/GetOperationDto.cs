namespace Senswave.Devices.Api.Operations.Contracts.GetOperations;

public class GetOperationDto
{
    public Guid Id { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string OperationType {  get; set; } = string.Empty;
}