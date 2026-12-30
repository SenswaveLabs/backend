using Senswave.Abstractions.Resulting;
using Senswave.Devices.Api.DataPoints.GetDataPoint;
using Senswave.Devices.Application.DataPoints.Features.GetDataPoints;

namespace Senswave.Devices.Api.DataPoints.GetDataPoints;

internal static class GetDataPointsExtensions
{
    internal static GetDataPointsResponse ToDataPointsResponse(this Result<GetDataPointsModel> result) => new()
    {
        Items = [.. result.Data.Items.Select(x => x.ToDataPointResponse())],
        Page = result.Data.Page,
        PageSize = result.Data.PageSize,
        TotalCount = result.Data.TotalCount
    };
}
