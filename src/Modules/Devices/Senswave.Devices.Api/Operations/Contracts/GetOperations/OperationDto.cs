using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Api.Operations.Contracts.GetOperations;

public class OperationDto
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid HomeId { get; set; } = Guid.Empty;
}