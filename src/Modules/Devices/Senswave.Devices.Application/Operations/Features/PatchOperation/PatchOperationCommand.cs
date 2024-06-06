
using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Enums;

namespace Senswave.Devices.Application.Operations.Features.PatchOperation;

public class PatchOperationCommand: BaseOperationCommand
{
    public Guid OwnerId { get; set; } = Guid.Empty;

    public Guid OperationId { get; set; } = Guid.Empty;
    public Guid DeviceId { get; set; } = Guid.Empty;
    
    public string Name { get; set; } = string.Empty;
    public new OperationType? Type { get; set; }
    
    public new bool? IsJsonMatch { get; set; }
    public string Topic { get; set; } = string.Empty;
}