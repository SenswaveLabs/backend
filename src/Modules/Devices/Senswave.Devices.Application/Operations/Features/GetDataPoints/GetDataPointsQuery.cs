namespace Senswave.Devices.Application.Operations.Features.GetDataPoints;

public class GetDataPointsQuery : IQuery<List<DataPoint>>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid DeviceId { get; set; } = Guid.Empty;
}
