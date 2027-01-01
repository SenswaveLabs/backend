using Senswave.Devices.Application.DataPoints.Features.GetDataPoint;

namespace Senswave.Devices.Application.DataPoints.Features.GetDataPoints;

public class GetDataPointsModel
{
    public IReadOnlyCollection<DataPointModel> Items { get; set; } = [];

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }
}
