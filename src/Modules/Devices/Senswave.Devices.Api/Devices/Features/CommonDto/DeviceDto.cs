namespace Senswave.Devices.Api.Devices.Features.CommonDto;

public record DeviceDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }
    public Guid? RoomId { get; set; }
    public OperationDTO? Operation { get; set; }
}
