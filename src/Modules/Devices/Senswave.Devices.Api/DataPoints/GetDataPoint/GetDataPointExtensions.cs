using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.DataPoints.Features.GetDataPoint;

namespace Senswave.Devices.Api.DataPoints.GetDataPoint;

internal static class GetDataPointExtensions
{
    internal static GetDataPointResponse ToDataPointResponse(this DataPointModel dataPoint) => new()
    {
        Id = dataPoint.Id,
        Topic = dataPoint.Topic,
        DataSourceId = dataPoint.DataSourceId,
        DeviceId = dataPoint.DeviceId
    };

    internal static GetDataPointResponse ToDataPointResponse(this Result<DataPointModel> result) => result.Data.ToDataPointResponse();
}
