namespace Senswave.Devices.Application.DataPoints.Features.GetDataPoints;

public class GetDataPointsQuery : IQuery<GetDataPointsModel>
{
    public Guid UserId { get; set; }

    public Guid HomeId { get; set; }

    public int Page { get; set; } = 1;

    public int Size { get; set; } = 10;
}
