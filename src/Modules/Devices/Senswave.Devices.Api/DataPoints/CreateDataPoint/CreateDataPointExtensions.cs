using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.DataPoints.Features.CreateDataPoint;

namespace Senswave.Devices.Api.DataPoints.CreateDataPoint;

internal static class CreateDataPointExtensions
{
    internal static CreateDataPointCommand ToCommand(this CreateDataPointRequest request, Guid userId) => new()
    {
        UserId = userId,
        HomeId = request.HomeId,
        Topic = request.Topic
    };

    internal static CreateDataPointResponse ToCreateDataPointResponse(this Result<Guid> result) => new()
    {
        Id = result.Data
    };
}
