using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Api.Homes.Features.GetCurrentHome;

public static class GetCurrentHomeExtensions
{
    public static CurrentHomeResponse ToResponse(this Home home) => new()
    {
        Id = home.Id,
        DataSourceId = home.DataSourceReference?.DataSourceId,
        Icon = home.Icon,
        Name = home.Name
    };
}