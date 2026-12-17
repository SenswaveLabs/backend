namespace Senswave.Devices.Application.Devices.Features.DeleteDeviceV2;

public class DeleteDeviceV2Command : ICommand
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid DeviceId { get; set; } = Guid.Empty;
}
