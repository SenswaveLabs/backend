using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.Operations.Features.GetDataPoints;

namespace Senswave.Devices.Api.Operations.GetDataPoints;

internal static class GetDataPointsExtensions
{
    public static GetDataPointsResponse ToResponse(this Result<List<DataPoint>> result) => new()
    {
        DataPoints = [.. result.Data.Select(x => new DataPointDto
        {
            DataSourceReferenceId = x.DataSourceReferenceId,
            Topic = x.Topic,
            CreatedAt = x.CreatedAtUtc,
            Usage = x.Usage.ToText(),
            OperationIds = x.OperationIds
        })]
    };

    private static string ToText(this DataPointUsage usage) => usage switch
    {
        DataPointUsage.Free => "Free",
        DataPointUsage.ThisDevice => "ThisDevice",
        DataPointUsage.OtherDevice => "OtherDevice",
        _ => "Unknown"
    };
}
