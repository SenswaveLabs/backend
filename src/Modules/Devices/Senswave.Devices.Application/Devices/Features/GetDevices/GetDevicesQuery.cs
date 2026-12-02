namespace Senswave.Devices.Application.Devices.Features.GetDevices;

public sealed class GetDevicesQuery : IQuery<GetDevicesModel>
{
    public Guid UserId { get; init; }
    public Guid? HomeId { get; init; }
    public Guid? RoomId { get; init; }
    public int Page { get; init; } = 1;
    public int Size { get; init; } = 10;
}
