using Senswave.Abstractions.Resulting;
using Senswave.Homes.Api.Homes.Shared;
using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Api.Homes.Features.GetCurrentHome;

public static class GetCurrentHomeExtensionsHomeExtensions
{
    public static GetCurrentHomeResponse ToHomeResponse(this Result<Home> result, Guid userId)
    {
        var homeDto = new GetCurrentHomeResponse
        {
            Id = result.Data.Id,
            Name = result.Data.Name,
            DataSourceId = result.Data.DataSourceReference?.DataSourceId,
            Icon = result.Data.Icon,
            IsOwner = result.Data.OwnerId == userId
        };

        if (result.Data.Location != null)
        {
            homeDto.Location = result.Data.Location.ToDto();
        }

        return homeDto;
    }
}