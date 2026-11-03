namespace Senswave.Devices.Application.Devices.Features.DisplayDevicesV2;

public class DisplayDevicesV2Query : IQuery<DisplayDevicesV2Model>
{
    public Guid UserId { get; set; }
    public Guid? HomeReferenceId { get; set; }
    public Guid? RoomId { get; set; }
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 10;
}
