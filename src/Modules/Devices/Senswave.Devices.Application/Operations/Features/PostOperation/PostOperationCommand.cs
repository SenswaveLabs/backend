using Senswave.Devices.Application.Operations.Features;

namespace Senswave.Devices.Application.Operations.Features.PostOperation;

public class PostOperationCommand : BaseOperationCommand
{
    public Guid OwnerId { get; set; } = Guid.Empty;
    public Guid DeviceId { get; set; } = Guid.Empty;
    
    public string Name { get; set; } = string.Empty;
    
    public string Topic { get; set; } = string.Empty;
}
