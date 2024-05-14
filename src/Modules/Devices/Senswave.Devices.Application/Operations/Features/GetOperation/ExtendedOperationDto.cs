using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Application.Operations.Features.GetOperation;

public class ExtendedOperationDto
{
    public Operation Operation { get; set; }
    public string Topic { get; set; } = string.Empty;
}