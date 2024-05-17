namespace Senswave.Devices.Api.Operations.Contracts.GetOperations;

public class OperationDto
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Name { get; set; } = string.Empty;
}