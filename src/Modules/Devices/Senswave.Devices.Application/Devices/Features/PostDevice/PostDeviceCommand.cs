using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Enums;

namespace Senswave.Devices.Application.Devices.Features.PostDevice;

public class PostDeviceCommand : ICommand<Device>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;
    public Guid? RoomId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;
    
}