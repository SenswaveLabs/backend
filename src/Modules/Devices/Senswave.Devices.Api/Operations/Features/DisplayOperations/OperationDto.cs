namespace Senswave.Devices.Api.Operations.Features.DisplayOperations;

public class OperationDto
{
    public Guid Id { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string OperationType { get; set; } = string.Empty;
}