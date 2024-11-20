namespace Senswave.Devices.Api.ShareDevices.Features.PostDeviceSharings;

public class PostDeviceSharingsItemDto
{
    public Guid DeviceId { get; set; } = Guid.Empty;

    public string SharingType { get; set; } = string.Empty;
}