using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Application.Operations.Features.PatchOperation;

public class PatchOperationCommand : ICommand<Guid>
{
    public Guid OwnerId { get; set; } = Guid.Empty;

    public Guid OperationId { get; set; } = Guid.Empty;
    public Guid DeviceId { get; set; } = Guid.Empty;
    
    public string Name { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;

    public string OperationConfiguration { get; set; } = "{}";
    public OperationType Type { get; set; }
    public bool IsJsonMatch { get; set; }
}