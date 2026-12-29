using Senswave.Abstractions.Resulting;
using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Api.Homes.Features.GetHomeDataSourceState;

internal static class GetHomeDataSourceStateExtensions
{
    public static GetHomeDataSourceStateResponse ToStateResponse(this Result<DataSourceModel> result) => new()
    {
        Id = result.Data.Id,
        State = result.Data.State
    };
}
