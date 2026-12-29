using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Api.Homes.Shared;

internal static class HomeDataSourceExtensions
{
    public static HomeDataSourceDto ToDto(this DataSourceModel dataSource) => new()
    {
        Id = dataSource.Id,
        Name = dataSource.Name
    };
}
