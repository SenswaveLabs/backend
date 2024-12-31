using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Application.Operations.Features.DisplayOperation;

public class ExtendedOperationModel
{
    public Operation Operation { get; set; }
    public string Topic { get; set; } = string.Empty;
}