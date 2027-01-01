namespace Senswave.Devices.Application.DataPoints.Features.GetDataPoint;

public class GetDataPointQuery : IQuery<DataPointModel>
{
    public Guid UserId { get; set; }

    public Guid DataPointId { get; set; }
}
