using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.DataPoints.Features.GetDataPoint;

namespace Senswave.Devices.Api.DataPoints.GetDataPoint;

internal static class GetDataPointExtensions
{
    internal static GetDataPointResponse ToDataPointResponse(this Result<DataPointModel> result) => new()
    {
        Id = result.Data.Id,
        Topic = result.Data.Topic,
        DataSourceId = result.Data.DataSourceId,
        DeviceId = result.Data.DeviceId
    };
}
