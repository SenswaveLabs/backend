using Senswave.Devices.Api.DataPoints.GetDataPoint;

namespace Senswave.Devices.Api.DataPoints.GetDataPoints;

public class GetDataPointsResponse
{
    public IReadOnlyCollection<GetDataPointResponse> Items { get; set; } = [];

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }
}
