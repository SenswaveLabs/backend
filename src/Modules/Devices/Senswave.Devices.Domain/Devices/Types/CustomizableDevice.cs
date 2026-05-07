using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.TileTypes;

namespace Senswave.Devices.Domain.Devices.Types;

public class CustomizableDevice(Device device, IDeviceTile deviceTile, ILogger<CustomizableDevice> logger) : IDevice
{
    protected readonly Device _device = device;

    protected readonly IDeviceTile _tile = deviceTile;

    protected readonly ILogger<CustomizableDevice> _logger = logger;

    public Guid Id => _device.Id;

    public IDeviceTile Tile => _tile;

    public Device AsEntity() => _device;

    public Result<DisplayDeviceModel> ToDisplay() => throw new NotImplementedException();
}
